param(
    [Parameter(Mandatory)][string]$PublishPath,
    [ValidateSet('win-x64', 'win-arm64')][string]$RuntimeIdentifier = 'win-x64'
)
$ErrorActionPreference = 'Stop'
$PublishPath = (Resolve-Path -LiteralPath $PublishPath).Path
foreach ($Required in 'RDPDesk.exe', 'lib/RDPDesk.dll', 'lib/RDPDesk.deps.json', 'lib/RDPDesk.runtimeconfig.json', 'lib/log4net.config', 'lib/AxMSTSCLib.dll', 'lib/MSTSCLib.dll', 'Licenses/NETworkManager.txt', 'Licenses/Dragablz.txt', 'Licenses/Dragablz.NOTICE.txt') {
    if (-not (Test-Path -LiteralPath "$PublishPath/$Required")) { throw "Missing release content: $Required" }
}
foreach ($Forbidden in 'Docs', 'RDPDesk.Portable.settings', 'RDPDesk', 'rdpdesk.config.json', 'RDPDesk.deps.json', 'RDPDesk.runtimeconfig.json', 'log4net.config') {
    if (Test-Path -LiteralPath "$PublishPath/$Forbidden") { throw "Unexpected runtime, system DLL or local configuration: $Forbidden" }
}
if (Get-ChildItem -LiteralPath $PublishPath -File | Where-Object { $_.Extension -in '.dll', '.pdb' }) {
    throw 'Assemblies and debug symbols must be under lib, not the application root'
}
if (Get-ChildItem -LiteralPath $PublishPath -Recurse -File | Where-Object { $_.Name -in 'mstscax.dll', 'coreclr.dll', 'hostfxr.dll', 'System.Private.CoreLib.dll', 'libloader.dll' }) {
    throw 'Unexpected runtime, system DLL or startup-hook loader'
}
$HostImage = [Text.Encoding]::UTF8.GetString([IO.File]::ReadAllBytes("$PublishPath/RDPDesk.exe"))
if (-not $HostImage.Contains("lib/RDPDesk.dll`0")) { throw 'Apphost must directly start lib/RDPDesk.dll' }
if (-not $HostImage.Contains('>PerMonitorV2<')) { throw 'WPF apphost must retain PerMonitorV2 DPI awareness in its manifest' }
$Config = Get-Content -LiteralPath "$PublishPath/lib/RDPDesk.runtimeconfig.json" -Raw | ConvertFrom-Json
if ($Config.runtimeOptions.includedFrameworks -or -not ($Config.runtimeOptions.frameworks | Where-Object { $_.name -eq 'Microsoft.WindowsDesktop.App' -and $_.version -like '10.*' })) {
    throw 'Expected a framework-dependent .NET 10 Windows Desktop application'
}
if ($Config.runtimeOptions.configProperties.STARTUP_HOOKS) { throw 'Startup-hook assembly relocation is not supported' }
$Deps = Get-Content -LiteralPath "$PublishPath/lib/RDPDesk.deps.json" -Raw | ConvertFrom-Json
foreach ($Target in $Deps.targets.PSObject.Properties.Value) {
    foreach ($Library in $Target.PSObject.Properties.Value) {
        foreach ($Asset in $Library.runtime.PSObject.Properties) {
            $FileName = [IO.Path]::GetFileName($Asset.Name)
            if (-not (Test-Path -LiteralPath "$PublishPath/lib/$FileName")) { throw "Missing runtime dependency: $FileName" }
        }
        foreach ($Asset in $Library.resources.PSObject.Properties) {
            $FileName = [IO.Path]::GetFileName($Asset.Name)
            if (-not (Test-Path -LiteralPath "$PublishPath/lib/$($Asset.Value.locale)/$FileName")) { throw "Missing satellite resource: $($Asset.Name)" }
        }
    }
}
$ExpectedMachine = if ($RuntimeIdentifier -eq 'win-arm64') { 0xAA64 } else { 0x8664 }
$Reader = [IO.BinaryReader]::new([IO.File]::OpenRead("$PublishPath/RDPDesk.exe"))
try {
    $Reader.BaseStream.Position = 0x3c
    $PeOffset = $Reader.ReadInt32()
    $Reader.BaseStream.Position = $PeOffset
    if ($Reader.ReadUInt32() -ne 0x4550 -or $Reader.ReadUInt16() -ne $ExpectedMachine) { throw 'Application executable architecture mismatch' }
    $Reader.BaseStream.Position = $PeOffset + 24 + 68
    if ($Reader.ReadUInt16() -ne 2) { throw 'Expected a GUI apphost with native missing-runtime dialogs' }
} finally { $Reader.Dispose() }
foreach ($Wrapper in 'AxMSTSCLib.dll', 'MSTSCLib.dll') {
    $Reader = [IO.BinaryReader]::new([IO.File]::OpenRead("$PublishPath/lib/$Wrapper"))
    try {
        $Reader.BaseStream.Position = 0x3c
        $PeOffset = $Reader.ReadInt32()
        $Reader.BaseStream.Position = $PeOffset + 4
        if ($Reader.ReadUInt16() -ne 0x14c) { throw "Expected AnyCPU RDP wrapper: $Wrapper" }
        $Sections = $Reader.ReadUInt16()
        $Reader.BaseStream.Position = $PeOffset + 20
        $OptionalSize = $Reader.ReadUInt16()
        $Reader.BaseStream.Position = $PeOffset + 24
        if ($Reader.ReadUInt16() -ne 0x10b) { throw "Invalid AnyCPU PE header: $Wrapper" }
        $Reader.BaseStream.Position = $PeOffset + 24 + 96 + 14 * 8
        $ClrRva = $Reader.ReadUInt32()
        $Flags = $null
        for ($Index = 0; $Index -lt $Sections; $Index++) {
            $Reader.BaseStream.Position = $PeOffset + 24 + $OptionalSize + $Index * 40 + 8
            $VirtualSize = $Reader.ReadUInt32()
            $VirtualAddress = $Reader.ReadUInt32()
            $RawSize = $Reader.ReadUInt32()
            $RawOffset = $Reader.ReadUInt32()
            if ($ClrRva -ge $VirtualAddress -and $ClrRva -lt $VirtualAddress + [Math]::Max($VirtualSize, $RawSize)) {
                $Reader.BaseStream.Position = $RawOffset + ($ClrRva - $VirtualAddress) + 16
                $Flags = $Reader.ReadUInt32()
                break
            }
        }
        if ($null -eq $Flags -or ($Flags -band 1) -eq 0 -or ($Flags -band 0x20002) -ne 0) { throw "RDP wrapper must be IL-only without 32-bit requirements: $Wrapper" }
    } finally { $Reader.Dispose() }
}
Write-Host "Framework-dependent GUI publish validated: $RuntimeIdentifier, $PublishPath"
