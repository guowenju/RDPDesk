param(
    [Parameter(Mandatory)][string]$PublishPath,
    [Parameter(Mandatory)][string]$OutputPath,
    [string]$ExpectedVersion,
    [ValidateSet('win-x64', 'win-arm64')][string]$RuntimeIdentifier = 'win-x64'
)
$ErrorActionPreference = 'Stop'
$PublishPath = (Resolve-Path -LiteralPath $PublishPath).Path
& "$PSScriptRoot/Test-Publish.ps1" -PublishPath $PublishPath -RuntimeIdentifier $RuntimeIdentifier
$Version = (Get-Item -LiteralPath "$PublishPath/RDPDesk.exe").VersionInfo.FileVersion
if ($Version -notmatch '^\d+\.\d+\.\d+\.\d+$') { throw "Invalid executable version: $Version" }
if ($ExpectedVersion -and $ExpectedVersion.TrimStart('v') -cne $Version) { throw 'Tag must match the executable version' }
New-Item -ItemType Directory -Path $OutputPath -Force | Out-Null
$OutputPath = (Resolve-Path -LiteralPath $OutputPath).Path
if ($OutputPath -eq $PublishPath -or $OutputPath.StartsWith($PublishPath + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) {
    throw 'Package output must be outside the publish folder'
}
Add-Type -AssemblyName System.IO.Compression.FileSystem
& "$PSScriptRoot/Build-Msi.ps1" -PublishPath $PublishPath -OutputPath $OutputPath -RuntimeIdentifier $RuntimeIdentifier
$MsiName = "RDPDesk_${Version}_Setup_${RuntimeIdentifier}.msi"
$MsiHash = Get-FileHash -LiteralPath (Join-Path $OutputPath $MsiName) -Algorithm SHA256
$Hashes = @("$($MsiHash.Hash.ToLowerInvariant())  $MsiName")
$Hashes += foreach ($Kind in 'Archive', 'Portable') {
    $Name = "RDPDesk_${Version}_${Kind}_${RuntimeIdentifier}.zip"
    $ZipPath = Join-Path $OutputPath $Name
    if (Test-Path -LiteralPath $ZipPath) { throw "Package already exists: $ZipPath" }
    [IO.Compression.ZipFile]::CreateFromDirectory($PublishPath, $ZipPath, [IO.Compression.CompressionLevel]::Optimal, $false)
    if ($Kind -eq 'Portable') {
        $Zip = [IO.Compression.ZipFile]::Open($ZipPath, [IO.Compression.ZipArchiveMode]::Update)
        try { $null = $Zip.CreateEntry('RDPDesk.Portable.settings') } finally { $Zip.Dispose() }
    }
    $Hash = Get-FileHash -LiteralPath $ZipPath -Algorithm SHA256
    "$($Hash.Hash.ToLowerInvariant())  $Name"
}
$Hashes | Set-Content -LiteralPath "$OutputPath/RDPDesk_${Version}_SHA256SUMS_${RuntimeIdentifier}" -Encoding ascii
