param(
    [Parameter(Mandatory)][string]$PublishPath,
    [Parameter(Mandatory)][string]$OutputPath,
    [ValidateSet('win-x64', 'win-arm64')][string]$RuntimeIdentifier = 'win-x64'
)
$ErrorActionPreference = 'Stop'
$PublishPath = (Resolve-Path -LiteralPath $PublishPath).Path
& "$PSScriptRoot/Test-Publish.ps1" -PublishPath $PublishPath -RuntimeIdentifier $RuntimeIdentifier
$Version = (Get-Item -LiteralPath "$PublishPath/RDPDesk.exe").VersionInfo.FileVersion
if ($Version -notmatch '^(\d+)\.(\d+)\.(\d+)\.(\d+)$') { throw 'Expected a four-part application version' }
$Year, $Month, $Day, $Revision = $Version.Split('.') | ForEach-Object { [int]$_ }
if ($Year -lt 2000 -or $Year -gt 2255 -or $Month -lt 1 -or $Month -gt 12 -or $Day -lt 1 -or $Day -gt 31 -or $Revision -gt 999) {
    throw 'MSI version mapping requires year 2000..2255, month 1..12, day 1..31 and revision 0..999'
}
# MSI compares only three fields: YY.month.(day*1000+revision).
$MsiVersion = "$($Year - 2000).$Month.$($Day * 1000 + $Revision)"
# Stable product identity per version/architecture prevents duplicate same-version installs.
# Custom UUID v8, derived from a product-specific SHA256 hash. Never change this seed.
$Hasher = [Security.Cryptography.SHA256]::Create()
try { $IdentityHash = $Hasher.ComputeHash([Text.Encoding]::UTF8.GetBytes("RDPDesk.Setup|$RuntimeIdentifier|$Version")) }
finally { $Hasher.Dispose() }
[byte[]]$IdentityBytes = $IdentityHash[0..15]
$IdentityBytes[7] = ($IdentityBytes[7] -band 0x0f) -bor 0x80
$IdentityBytes[8] = ($IdentityBytes[8] -band 0x3f) -bor 0x80
$ProductCode = [guid]::new($IdentityBytes).ToString('B').ToUpperInvariant()
$OutputPath = [IO.Path]::GetFullPath($OutputPath)
if ($OutputPath -eq $PublishPath -or $OutputPath.StartsWith($PublishPath + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) {
    throw 'MSI output must be outside the publish folder'
}
$ExpectedMsi = Join-Path $OutputPath "RDPDesk_${Version}_Setup_${RuntimeIdentifier}.msi"
if (Test-Path -LiteralPath $ExpectedMsi) { throw "Package already exists: $ExpectedMsi" }
Push-Location "$PSScriptRoot/../Source"
try {
    $Platform = $RuntimeIdentifier.Substring(4)
    # WiX incremental tracking does not reliably invalidate version/RID preprocessor constants.
    dotnet build RDPDesk.Setup/RDPDesk.Setup.wixproj -t:Rebuild -c Release "-p:InstallerPlatform=$Platform" "-p:RuntimeIdentifier=$RuntimeIdentifier" "-p:PublishPath=$PublishPath" "-p:ApplicationVersion=$Version" "-p:MsiVersion=$MsiVersion" "-p:ProductCode=$ProductCode" "-p:OutputPath=$OutputPath/" --nologo
    if ($LASTEXITCODE -ne 0) { throw 'MSI build failed' }
} finally { Pop-Location }
if (-not (Test-Path -LiteralPath $ExpectedMsi)) { throw "Expected MSI was not generated: $ExpectedMsi" }
& "$PSScriptRoot/Test-Msi.ps1" -Path $ExpectedMsi -ApplicationVersion $Version -RuntimeIdentifier $RuntimeIdentifier
