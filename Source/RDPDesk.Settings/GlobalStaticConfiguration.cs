using RDPDesk.Models.Appearance;
using RDPDesk.Models.RemoteDesktop;
using RDPDesk.Utilities;
using RDPDesk.Utilities.ActiveDirectory;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

// ReSharper disable InconsistentNaming
namespace RDPDesk.Settings;
/// <summary>
///     Default values of the settings and constants of the application.
///     A default usually has the name of its <see cref = "SettingsInfo"/> property and is only used for new settings
///     (saved values are kept). Members are grouped by feature, constants of a feature follow its defaults.
/// </summary>
public static class GlobalStaticConfiguration
{
    // Application
    public static int ApplicationUIRefreshInterval => 2500; // ms
    public static int ApplicationUIDelayInterval => 1000; // ms
    // Type to search (average type speed --> 187 chars/min)
    public static TimeSpan SearchDispatcherTimerTimeSpan => new(0, 0, 0, 0, 750);
    /// <summary>
    ///     Tolerance for comparing two doubles (e.g. a resized panel width) that only need to be "close enough".
    /// </summary>
    public static double FloatPointFix => 1.0;
    // Profiles
    public static bool Profile_TagsMatchAny => true;
    public static double Profile_WidthCollapsed => 40; // px
    public static double Profile_MaxWidthExpanded => 500; // px
    /// <summary>
    ///     AES key size and PBKDF2 iterations of encrypted profile files. Used to decrypt existing files too: changing
    ///     them makes these files unreadable.
    /// </summary>
    public static int Profile_EncryptionKeySize => 256; // bits
    public static int Profile_EncryptionIterations => 1000000;
    public static string CsvFileExtensionFilter => "CSV-File (*.csv)|*.csv";
    // General
    public static int General_BackgroundJobInterval => 5; // min
    public static int General_HistoryListEntries => 10;
    // Window
    public static bool SplashScreen_Enabled => false;
    public static int Window_MaxTabWidth => 300; // px
    // Appearance
    public static string Appearance_Theme => "Dark";
    // Mint (additional accent, see ThemeVariants): calmer than Lime, better contrast on light backgrounds. Only for new
    // installations, the accent is saved in the settings.
    public static string Appearance_Accent => "Mint";
    public static bool Appearance_UseCustomTheme => false;
    public static AnimationMode Appearance_Animations => AnimationMode.System;
    // Medium for new installations (subtle, static); saved in the settings
    public static AccentGlowIntensity Appearance_AccentGlowIntensity => AccentGlowIntensity.Medium;
    // Transparency of the main window, the windows of dragged-out tabs, the status window and the notifications
    // (percent, 0 = opaque); more than 30 % makes the texts hard to read
    public static bool Appearance_UseTransparency => false;
    public static int Appearance_Transparency => 5; // %
    public static int Appearance_TransparencyMin => 1; // %
    public static int Appearance_TransparencyMax => 30; // %
    public static bool Network_ResolveHostnamePreferIPv4 => true;
    // Status
    public static bool Status_ShowWindowOnNetworkChange => true;
    public static int Status_WindowCloseTime => 10; // s
    // Hotkeys (key = System.Windows.Forms.Keys, modifier = sum of Alt 1, Ctrl 2, Shift 4, Win 8)
    public static int HotKey_ShowWindowKey => 79; // O
    public static int HotKey_ShowWindowModifier => 3; // Ctrl + Alt
    public static int HotKey_RunCommandKey => 80; // P
    public static int HotKey_RunCommandModifier => 3; // Ctrl + Alt
    // Run command
    public static int RunCommand_HistoryEntries => 20;
    public static bool RunCommand_ShowKeyHints => true;
    // Profiles
    public static bool Profile_ExpandProfileView => true;
    public static double Profile_DefaultWidthExpanded => 250; // px
    public static bool Profiles_IsDailyBackupEnabled => true;
    public static int Profiles_MaximumNumberOfBackups => 10;
    // Profiles (Active Directory import), the port depends on UseSsl
    public static bool Profiles_ImportActiveDirectoryUseSsl => true;
    public static int Profiles_ImportActiveDirectoryPort_Ldap => 389;
    public static int Profiles_ImportActiveDirectoryPort_Ldaps => 636;
    public static bool Profiles_ImportActiveDirectoryExcludeDisabledAccounts => true;
    public static ActiveDirectoryAuthenticationMode Profiles_ImportActiveDirectoryAuthMode => ActiveDirectoryAuthenticationMode.CurrentUser;
    // Settings
    public static bool Settings_IsDailyBackupEnabled => true;
    public static int Settings_MaximumNumberOfBackups => 10;
    // Remote Desktop
    public static bool RemoteDesktop_UseCurrentViewSize => true;
    public static int RemoteDesktop_ScreenWidth => 1280;
    public static int RemoteDesktop_ScreenHeight => 768;
    public static int RemoteDesktop_ColorDepth => 32; // bits
    public static int RemoteDesktop_Port => 3389;
    public static bool RemoteDesktop_ViewOnly => false;
    public static bool RemoteDesktop_GatewayServerBypassLocalAddresses => true;
    public static GatewayUserSelectedCredsSource RemoteDesktop_GatewayServerLogonMethod => GatewayUserSelectedCredsSource.Any;
    public static bool RemoteDesktop_GatewayServerShareCredentialsWithRemoteComputer => true;
    public static AudioRedirectionMode RemoteDesktop_AudioRedirectionMode => AudioRedirectionMode.PlayOnThisComputer;
    public static AudioCaptureRedirectionMode RemoteDesktop_AudioCaptureRedirectionMode => AudioCaptureRedirectionMode.DoNotRecord;
    public static KeyboardHookMode RemoteDesktop_KeyboardHookMode => KeyboardHookMode.OnTheRemoteComputer;
    public static bool RemoteDesktop_RedirectClipboard => true;
    public static bool RemoteDesktop_EnableCredSspSupport => true;
    public static uint RemoteDesktop_AuthenticationLevel => 2; // Warn if server authentication fails
    public static NetworkConnectionType RemoteDesktop_NetworkConnectionType => NetworkConnectionType.DetectAutomatically;
}
