[CmdletBinding()]
param([Parameter(Mandatory = $true)][string]$Path)
$ErrorActionPreference = 'Stop'
$ReleaseRoot = (Resolve-Path -LiteralPath $Path).Path
$Archives = @(Get-ChildItem -LiteralPath $ReleaseRoot -File -Filter 'RDPDesk_*_win-x64.zip' | Sort-Object Name)
if ($Archives.Count -eq 0) { throw 'No RDPDesk win-x64 ZIP archives found.' }
$Lines = $Archives | ForEach-Object {
    $Hash = Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256
    "$($Hash.Hash)  $($_.Name)"
}
$SumPath = Join-Path $ReleaseRoot 'SHA256SUMS'
[IO.File]::WriteAllText($SumPath, ($Lines -join "`n") + "`n", [Text.UTF8Encoding]::new($false))
