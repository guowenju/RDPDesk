param(
    [Parameter(Mandatory)][string]$PackagePath,
    [Parameter(Mandatory)][string]$OutputPath,
    [Parameter(Mandatory)][string]$Tag,
    [string]$Repository = 'guowenju/RDPDesk'
)
$ErrorActionPreference = 'Stop'
if ($Tag -notmatch '^v?(\d+\.\d+\.\d+\.\d+)$') { throw 'Expected a stable four-part version tag' }
$Version = $Matches[1]
if ($Repository -notmatch '^[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+$') { throw 'Invalid GitHub repository' }
$PackagePath = (Resolve-Path -LiteralPath $PackagePath).Path
$OutputPath = [IO.Path]::GetFullPath($OutputPath)
if (Test-Path -LiteralPath $OutputPath) { throw 'Use a fresh release output directory' }
$Checksums = @{}
foreach ($Rid in 'win-x64', 'win-arm64') {
    $Manifest = Join-Path $PackagePath "RDPDesk_${Version}_SHA256SUMS_${Rid}"
    $Lines = @(Get-Content -LiteralPath $Manifest)
    if ($Lines.Count -ne 3) { throw "Expected three packages for $Rid" }
    foreach ($Line in $Lines) {
        if ($Line -notmatch '^([a-fA-F0-9]{64})  (RDPDesk_[0-9.]+_(?:Archive|Portable|Setup)_win-(?:x64|arm64)\.(?:zip|msi))$') { throw 'Invalid checksum manifest entry' }
        $Hash, $Name = $Matches[1].ToLowerInvariant(), $Matches[2]
        $Allowed = @("RDPDesk_${Version}_Archive_${Rid}.zip", "RDPDesk_${Version}_Portable_${Rid}.zip", "RDPDesk_${Version}_Setup_${Rid}.msi")
        if ($Name -notin $Allowed -or $Checksums.ContainsKey($Name)) { throw 'Unexpected or duplicate release asset' }
        if ((Get-FileHash -LiteralPath (Join-Path $PackagePath $Name) -Algorithm SHA256).Hash.ToLowerInvariant() -cne $Hash) { throw "Checksum mismatch: $Name" }
        $Checksums[$Name] = $Hash
    }
}
New-Item -ItemType Directory -Path $OutputPath | Out-Null
$HashLines = foreach ($Name in ($Checksums.Keys | Sort-Object)) {
    Copy-Item -LiteralPath (Join-Path $PackagePath $Name) -Destination (Join-Path $OutputPath $Name)
    "$($Checksums[$Name])  $Name"
}
$SumName = "RDPDesk_${Version}_SHA256SUMS"
$HashLines | Set-Content -LiteralPath (Join-Path $OutputPath $SumName) -Encoding ascii
$BaseUrl = "https://github.com/$Repository/releases/download/$Tag"
$Notes = @("# RDPDesk $Version", '', '## Changes', '')
$Changelog = Get-Content -LiteralPath "$PSScriptRoot/../CHANGELOG.md" -Raw -Encoding utf8
$Section = [regex]::Match($Changelog, '(?ms)^## ' + [regex]::Escape($Version) + '\r?\n(.*?)(?=^## |\z)')
if (-not $Section.Success) { throw 'Add a matching version section to CHANGELOG.md before publishing' }
$Notes += $Section.Groups[1].Value.Trim()
$Notes += @('', '## Download', '', '| File | Architecture | SHA256 |', '| --- | --- | --- |')
foreach ($Rid in 'win-x64', 'win-arm64') {
    foreach ($Kind in 'Setup', 'Portable', 'Archive') {
        $Extension = if ($Kind -eq 'Setup') { 'msi' } else { 'zip' }
        $Name = "RDPDesk_${Version}_${Kind}_${Rid}.$Extension"
        $Notes += "| [$Name]($BaseUrl/$Name) | $Rid | ``$($Checksums[$Name])`` |"
    }
}
$Notes += @('', "[Download SHA256SUMS]($BaseUrl/$SumName)", '', '## Requirements and installation', '',
    '- Windows supported by .NET 10 Desktop Runtime, with the matching x64 or ARM64 architecture.',
    '- Install [.NET Desktop Runtime 10.0 (LTS)](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). Choose **Desktop Runtime**, then the **x64** or **Arm64** installer matching your RDPDesk download. The SDK is not required; the standalone .NET Runtime and ASP.NET Runtime do not include Windows desktop support.',
    '- Runtime files are not bundled. If the required runtime is missing, launching RDPDesk.exe displays the standard .NET download prompt.',
    '- Setup: machine-wide MSI installation with a Start menu shortcut and an optional desktop shortcut, checked by default. Settings and profiles default to `%USERPROFILE%\.vust\RDPDesk`. Close RDPDesk before upgrading.',
    '- Archive: extract the entire ZIP; settings and profiles default to `%USERPROFILE%\.vust\RDPDesk` unless custom paths or administrator policy override them.',
    '- Local preferences and logs remain under `%LocalAppData%\RDPDesk`. Existing AppData settings/profiles are not migrated or deleted.',
    '- Portable: extract the entire ZIP to a writable folder; configuration stays beside the executable unless custom paths or policy override it.',
    '- Packages are currently unsigned. User profiles and credentials are not included.', '',
    "[Source code](https://github.com/$Repository/tree/$Tag) | [GPL v3 license](https://github.com/$Repository/blob/$Tag/LICENSE)", '',
    "[RDPDesk](https://github.com/$Repository) is independently maintained by RDPDesk contributors. Copyright (c) 2026 RDPDesk contributors.", '',
    'Based on [NETworkManager](https://github.com/BornToBeRoot/NETworkManager) by BornToBeRoot and contributors. Upstream copyright (c) 2016-2026 BornToBeRoot. Bundled components retain their notices.')
$Notes | Set-Content -LiteralPath (Join-Path $OutputPath 'RELEASE_NOTES.md') -Encoding utf8
Write-Host "Prepared six packages, SHA256SUMS and release notes: $OutputPath"
