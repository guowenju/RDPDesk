param(
    [Parameter(Mandatory)][string]$Path,
    [Parameter(Mandatory)][string]$ApplicationVersion,
    [ValidateSet('win-x64', 'win-arm64')][string]$RuntimeIdentifier = 'win-x64'
)
$ErrorActionPreference = 'Stop'
$Path = (Resolve-Path -LiteralPath $Path).Path
$Installer = New-Object -ComObject WindowsInstaller.Installer
$Database = $Installer.OpenDatabase($Path, 0)
function Read-Table([string]$Query, [int]$Columns = 2) {
    $View = $Database.OpenView($Query)
    try {
        $null = $View.Execute()
        while ($Record = $View.Fetch()) {
            $Values = @(for ($Index = 1; $Index -le $Columns; $Index++) { $Record.StringData($Index) })
            , $Values
        }
    }
    finally { $null = $View.Close() }
}
try {
    $Properties = @{}
    foreach ($Row in (Read-Table 'SELECT `Property`, `Value` FROM `Property`')) { $Properties[$Row[0]] = $Row[1] }
    $Year, $Month, $Day, $Revision = $ApplicationVersion.Split('.') | ForEach-Object { [int]$_ }
    $ExpectedVersion = "$($Year - 2000).$Month.$($Day * 1000 + $Revision)"
    if ($Properties.ProductName -ne "RDPDesk $ApplicationVersion" -or $Properties.ProductVersion -ne $ExpectedVersion) { throw 'MSI product/version mismatch' }
    if ($Properties.UpgradeCode -ne '{7FEC61BF-6DDC-4719-A4C9-9AC472EB4E2D}' -or $Properties.ALLUSERS -ne '1') { throw 'MSI upgrade identity or scope mismatch' }
    $Platform = $RuntimeIdentifier.Substring(4)
    if ($Database.SummaryInformation(0).Property(7) -notlike "$Platform;*") { throw 'MSI architecture mismatch' }
    $Directories = @(Read-Table 'SELECT `Directory`, `Directory_Parent`, `DefaultDir` FROM `Directory`' 3)
    if (-not ($Directories | Where-Object { $_[0] -eq 'INSTALLFOLDER' -and $_[1] -eq 'ProgramFiles64Folder' -and $_[2] -eq 'RDPDesk' })) { throw 'Unexpected install directory' }
    $Files = @(Read-Table 'SELECT `FileName` FROM `File`' 1)
    foreach ($Required in 'RDPDesk.exe', 'RDPDesk.dll', 'RDPDesk.runtimeconfig.json', 'AxMSTSCLib.dll', 'MSTSCLib.dll') {
        if (-not ($Files | Where-Object { ($_[0] -split '\|')[-1] -eq $Required })) { throw "MSI missing $Required" }
    }
    if ($Files | Where-Object { ($_[0] -split '\|')[-1] -in @('mstscax.dll', 'coreclr.dll', 'hostfxr.dll', 'RDPDesk.Portable.settings', 'Default.json') }) { throw 'MSI contains a bundled runtime, system DLL or personal/portable data' }
    $DirectoryMap = @{}
    foreach ($Row in $Directories) { $DirectoryMap[$Row[0]] = $Row }
    function Get-InstallRelativeDirectory([string]$Id) {
        if ($Id -eq 'INSTALLFOLDER') { return '' }
        $Row = $DirectoryMap[$Id]
        if (-not $Row) { throw "Unknown MSI directory: $Id" }
        $Parent = Get-InstallRelativeDirectory $Row[1]
        $Name = (($Row[2] -split ':')[0] -split '\|')[-1]
        if ($Name -eq '.') { return $Parent }
        return "$Parent$Name/"
    }
    $ComponentDirectories = @{}
    foreach ($Row in (Read-Table 'SELECT `Component`, `Directory_` FROM `Component`')) { $ComponentDirectories[$Row[0]] = $Row[1] }
    $InstalledFiles = foreach ($Row in (Read-Table 'SELECT `FileName`, `Component_` FROM `File`')) {
        (Get-InstallRelativeDirectory $ComponentDirectories[$Row[1]]) + ($Row[0] -split '\|')[-1]
    }
    foreach ($Required in 'RDPDesk.exe', 'lib/RDPDesk.dll', 'lib/RDPDesk.deps.json', 'lib/RDPDesk.runtimeconfig.json', 'lib/log4net.config', 'lib/AxMSTSCLib.dll', 'lib/MSTSCLib.dll', 'lib/zh-CN/RDPDesk.Localization.resources.dll', 'Licenses/Dragablz.NOTICE.txt') {
        if ($Required -notin $InstalledFiles) { throw "MSI layout missing $Required" }
    }
    if ($InstalledFiles | Where-Object { $_ -like '*.dll' -and $_ -notlike 'lib/*' }) { throw 'MSI assemblies must be installed under lib' }
    if ($InstalledFiles | Where-Object { $_ -like 'Docs/*' }) { throw 'MSI must not contain offline help documents' }
    $Icons = @(Read-Table 'SELECT `Name` FROM `Icon`' 1)
    if (-not ($Icons | Where-Object { $_[0] -ceq $Properties.ARPPRODUCTICON })) { throw 'Installed apps icon missing' }
    $Shortcuts = @(Read-Table 'SELECT `Name`, `Directory_`, `WkDir`, `Target`, `Icon_`, `IconIndex`, `Component_` FROM `Shortcut`' 7)
    $FeatureComponents = @(Read-Table 'SELECT `Feature_`, `Component_` FROM `FeatureComponents`')
    $ShortcutFeatures = @{ ProgramMenuFolder = 'Main'; DesktopFolder = 'DesktopShortcut' }
    foreach ($Folder in $ShortcutFeatures.Keys) {
        $Rows = @($Shortcuts | Where-Object { $_[0] -eq 'RDPDesk' -and $_[1] -ceq $Folder })
        if ($Rows.Count -ne 1) { throw "Expected one RDPDesk shortcut in $Folder" }
        $null, $null, $WorkingDirectory, $Target, $Icon, $IconIndex, $Component = $Rows[0]
        if ($WorkingDirectory -cne 'INSTALLFOLDER' -or $Target -cne '[INSTALLFOLDER]RDPDesk.exe') { throw "$Folder shortcut must target the installed RDPDesk.exe directly" }
        if ($Icon -or $IconIndex) { throw "$Folder shortcut must use the default icon embedded in RDPDesk.exe" }
        $Owners = @($FeatureComponents | Where-Object { $_[1] -ceq $Component })
        if ($Owners.Count -ne 1 -or $Owners[0][0] -cne $ShortcutFeatures[$Folder]) { throw "$Folder shortcut must belong only to the $($ShortcutFeatures[$Folder]) feature" }
    }
    if ($Properties.CREATE_DESKTOP_SHORTCUT -ne '1') { throw 'Desktop shortcut must be checked by default' }
    $CheckBoxes = @(Read-Table 'SELECT `Property`, `Value` FROM `CheckBox`')
    if (-not ($CheckBoxes | Where-Object { $_[0] -eq 'CREATE_DESKTOP_SHORTCUT' -and $_[1] -eq '1' })) { throw 'Desktop shortcut checkbox is not connected to its default property' }
    $Features = @(Read-Table 'SELECT `Feature`, `Level` FROM `Feature`')
    if (-not ($Features | Where-Object { $_[0] -eq 'DesktopShortcut' -and $_[1] -eq '1' })) { throw 'Desktop shortcut must be an optional default-installed feature' }
    $Events = @(Read-Table 'SELECT `Dialog_`, `Control_`, `Event`, `Argument`, `Condition`, `Ordering` FROM `ControlEvent`' 6)
    foreach ($Event in 'AddLocal', 'Remove') {
        if (-not ($Events | Where-Object { $_[0] -eq 'ShortcutOptionsDlg' -and $_[1] -eq 'Next' -and $_[2] -eq $Event -and $_[3] -eq 'DesktopShortcut' -and $_[4] -like '*CREATE_DESKTOP_SHORTCUT*' })) { throw "Missing desktop feature checkbox event: $Event" }
    }
    if (-not ($Events | Where-Object { $_[0] -eq 'InstallDirDlg' -and $_[1] -eq 'Next' -and $_[2] -eq 'NewDialog' -and $_[3] -eq 'ShortcutOptionsDlg' -and [int]$_[5] -gt 4 }) -or
        -not ($Events | Where-Object { $_[0] -eq 'VerifyReadyDlg' -and $_[1] -eq 'Back' -and $_[3] -eq 'ShortcutOptionsDlg' -and $_[4] -eq 'NOT Installed' })) { throw 'Shortcut options page is not connected to the installation wizard' }
    $Upgrades = @(Read-Table 'SELECT `UpgradeCode`, `ActionProperty` FROM `Upgrade`')
    if (-not ($Upgrades | Where-Object { $_[1] -eq 'WIX_UPGRADE_DETECTED' }) -or -not ($Upgrades | Where-Object { $_[1] -eq 'WIX_DOWNGRADE_DETECTED' })) { throw 'Upgrade/downgrade detection missing' }
    if (-not ($Upgrades | Where-Object { $_[1] -eq 'RDPDESK_SAME_VERSION' })) { throw 'Same-version architecture switch guard missing' }
    if ($Upgrades | Where-Object { $_[0] -ne $Properties.UpgradeCode }) { throw 'Foreign product upgrade identity found' }
    Write-Host "MSI metadata, $RuntimeIdentifier payload, shortcut and upgrade checks passed: $Path"
}
finally {
    [void][Runtime.InteropServices.Marshal]::FinalReleaseComObject($Database)
    [void][Runtime.InteropServices.Marshal]::FinalReleaseComObject($Installer)
}
