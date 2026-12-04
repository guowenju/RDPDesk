#Requires -Version 5.1
<#
.SYNOPSIS
Build, test and package both RDPDesk release architectures without launching the application.
.EXAMPLE
    .\Scripts\Build-Release.ps1
.EXAMPLE
    .\Scripts\Build-Release.ps1 -OutputPath .\artifacts\my-build
#>
[CmdletBinding()]
param(
    # Must not exist. Relative paths are resolved against the caller's current directory.
    [string]$OutputPath
)

$ErrorActionPreference = 'Stop'
if ($env:OS -ne 'Windows_NT') { throw 'RDPDesk release builds require Windows.' }
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) { throw 'Install the .NET SDK specified in Source/global.json.' }

$RepositoryRoot = Split-Path $PSScriptRoot -Parent
$SourcePath = Join-Path $RepositoryRoot 'Source'
$AssemblyInfo = Get-Content -LiteralPath (Join-Path $SourcePath 'GlobalAssemblyInfo.cs') -Raw
$VersionMatch = [regex]::Match($AssemblyInfo, 'AssemblyVersion\("(\d+\.\d+\.\d+\.\d+)"\)')
if (-not $VersionMatch.Success) { throw 'Cannot read the four-part version from Source/GlobalAssemblyInfo.cs.' }
$Version = $VersionMatch.Groups[1].Value

if ([string]::IsNullOrWhiteSpace($OutputPath)) {
    $BuildName = 'rdpdesk-{0}-{1}-{2}' -f $Version, (Get-Date -Format 'yyyyMMdd-HHmmss'), ([guid]::NewGuid().ToString('N').Substring(0, 6))
    $OutputPath = Join-Path (Join-Path $RepositoryRoot 'artifacts') $BuildName
}
$OutputPath = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputPath)
if (Test-Path -LiteralPath $OutputPath) { throw "Output already exists. Choose a new directory: $OutputPath" }
New-Item -ItemType Directory -Path $OutputPath | Out-Null
$PackagesPath = Join-Path $OutputPath 'packages'
$ReleasePath = Join-Path $OutputPath 'release'

function Invoke-DotNet {
    param([string[]]$Arguments)
    & dotnet @Arguments
    if ($LASTEXITCODE -ne 0) { throw "dotnet $($Arguments -join ' ') failed (exit $LASTEXITCODE)." }
}

Write-Host "Building RDPDesk $Version"
Write-Host "Output: $OutputPath"
Push-Location $SourcePath
try {
    # Source/global.json selects both the SDK and Microsoft.Testing.Platform runner.
    Write-Host '[1/8] Check SDK'
    Invoke-DotNet -Arguments @('--version')
    Write-Host '[2/8] Build Release solution'
    Invoke-DotNet -Arguments @('build', 'RDPDesk.sln', '-c', 'Release', '--nologo')
    Write-Host '[3/8] Run tests'
    Invoke-DotNet -Arguments @('test', '--project', 'RDPDesk.Tests/RDPDesk.Tests.csproj', '-c', 'Release', '--no-build')

    $Step = 4
    foreach ($Rid in 'win-x64', 'win-arm64') {
        $PublishPath = Join-Path (Join-Path $OutputPath 'publish') $Rid
        Write-Host "[$Step/8] Publish $Rid"
        Invoke-DotNet -Arguments @('publish', 'RDPDesk/RDPDesk.csproj', '-c', 'Release', '-r', $Rid,
            '--self-contained', 'false', '-p:PublishTrimmed=false', '-p:PublishSingleFile=false', '-o', $PublishPath, '--nologo')
        $Step++
        Write-Host "[$Step/8] Package and validate $Rid (MSI, Archive ZIP, Portable ZIP)"
        & (Join-Path $PSScriptRoot 'Package-Release.ps1') -PublishPath $PublishPath -OutputPath $PackagesPath -RuntimeIdentifier $Rid -ExpectedVersion $Version
        $Step++
    }

    Write-Host '[8/8] Prepare combined checksums and GitHub release notes'
    & (Join-Path $PSScriptRoot 'Prepare-Release.ps1') -PackagePath $PackagesPath -OutputPath $ReleasePath -Tag "v$Version"
}
finally {
    Pop-Location
}

Write-Host ''
Write-Host 'Build completed. Six packages, SHA256SUMS and RELEASE_NOTES.md:' -ForegroundColor Green
Write-Host $ReleasePath -ForegroundColor Green
