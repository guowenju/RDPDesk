//using System.Collections.Generic;
using RDPDesk.Controls;
using RDPDesk.Models;
using RDPDesk.Models.RemoteDesktop;
using RDPDesk.Settings;
using System.Security;
using System.Xml.Serialization;

// ReSharper disable InconsistentNaming
// ReSharper disable PropertyCanBeMadeInitOnly.Global
// ReSharper disable UnusedAutoPropertyAccessor.Global

namespace RDPDesk.Profiles;

/// <summary>
///     Class represents a profile.
/// </summary>
public class ProfileInfo
{
    /// <summary>
    ///     Initializes a new instance of the<see cref="ProfileInfo" /> class.
    /// </summary>
    public ProfileInfo()
    {
    }

    /// <summary>
    ///     Initializes a new instance of the<see cref="ProfileInfo" /> class with properties.
    /// </summary>
    public ProfileInfo(ProfileInfo profile)
    {
        Name = profile.Name;
        Host = profile.Host;
        Description = profile.Description;
        Group = profile.Group;
        TagsCollection = profile.TagsCollection;
        ImportSource = profile.ImportSource;
        ImportSourceId = profile.ImportSourceId;

        IsDynamic = profile.IsDynamic;

        // Remote Desktop
        RemoteDesktop_Enabled = profile.RemoteDesktop_Enabled;
        RemoteDesktop_InheritHost = profile.RemoteDesktop_InheritHost;
        RemoteDesktop_Host = profile.RemoteDesktop_Host;
        RemoteDesktop_UseCredentials = profile.RemoteDesktop_UseCredentials;
        RemoteDesktop_Username = profile.RemoteDesktop_Username;
        RemoteDesktop_Domain = profile.RemoteDesktop_Domain;
        RemoteDesktop_Password = profile.RemoteDesktop_Password;
        RemoteDesktop_AdminSession = profile.RemoteDesktop_AdminSession;
        RemoteDesktop_OverrideDisplay = profile.RemoteDesktop_OverrideDisplay;
        RemoteDesktop_AdjustScreenAutomatically = profile.RemoteDesktop_AdjustScreenAutomatically;
        RemoteDesktop_UseCurrentViewSize = profile.RemoteDesktop_UseCurrentViewSize;
        RemoteDesktop_UseFixedScreenSize = profile.RemoteDesktop_UseFixedScreenSize;
        RemoteDesktop_ScreenWidth = profile.RemoteDesktop_ScreenWidth;
        RemoteDesktop_ScreenHeight = profile.RemoteDesktop_ScreenHeight;
        RemoteDesktop_UseCustomScreenSize = profile.RemoteDesktop_UseCustomScreenSize;
        RemoteDesktop_CustomScreenWidth = profile.RemoteDesktop_CustomScreenWidth;
        RemoteDesktop_CustomScreenHeight = profile.RemoteDesktop_CustomScreenHeight;
        RemoteDesktop_OverrideColorDepth = profile.RemoteDesktop_OverrideColorDepth;
        RemoteDesktop_ColorDepth = profile.RemoteDesktop_ColorDepth;
        RemoteDesktop_OverridePort = profile.RemoteDesktop_OverridePort;
        RemoteDesktop_Port = profile.RemoteDesktop_Port;
        RemoteDesktop_OverrideViewOnly = profile.RemoteDesktop_OverrideViewOnly;
        RemoteDesktop_ViewOnly = profile.RemoteDesktop_ViewOnly;
        RemoteDesktop_OverrideCredSspSupport = profile.RemoteDesktop_OverrideCredSspSupport;
        RemoteDesktop_EnableCredSspSupport = profile.RemoteDesktop_EnableCredSspSupport;
        RemoteDesktop_OverrideAuthenticationLevel = profile.RemoteDesktop_OverrideAuthenticationLevel;
        RemoteDesktop_AuthenticationLevel = profile.RemoteDesktop_AuthenticationLevel;
        RemoteDesktop_OverrideGatewayServer = profile.RemoteDesktop_OverrideGatewayServer;
        RemoteDesktop_EnableGatewayServer = profile.RemoteDesktop_EnableGatewayServer;
        RemoteDesktop_GatewayServerHostname = profile.RemoteDesktop_GatewayServerHostname;
        RemoteDesktop_GatewayServerBypassLocalAddresses = profile.RemoteDesktop_GatewayServerBypassLocalAddresses;
        RemoteDesktop_GatewayServerLogonMethod = profile.RemoteDesktop_GatewayServerLogonMethod;
        RemoteDesktop_GatewayServerShareCredentialsWithRemoteComputer =
            profile.RemoteDesktop_GatewayServerShareCredentialsWithRemoteComputer;
        RemoteDesktop_UseGatewayServerCredentials = profile.RemoteDesktop_UseGatewayServerCredentials;
        RemoteDesktop_GatewayServerUsername = profile.RemoteDesktop_GatewayServerUsername;
        RemoteDesktop_GatewayServerDomain = profile.RemoteDesktop_GatewayServerDomain;
        RemoteDesktop_GatewayServerPassword = profile.RemoteDesktop_GatewayServerPassword;
        RemoteDesktop_OverrideAudioRedirectionMode = profile.RemoteDesktop_OverrideAudioRedirectionMode;
        RemoteDesktop_AudioRedirectionMode = profile.RemoteDesktop_AudioRedirectionMode;
        RemoteDesktop_OverrideAudioCaptureRedirectionMode = profile.RemoteDesktop_OverrideAudioCaptureRedirectionMode;
        RemoteDesktop_AudioCaptureRedirectionMode = profile.RemoteDesktop_AudioCaptureRedirectionMode;
        RemoteDesktop_OverrideApplyWindowsKeyCombinations = profile.RemoteDesktop_OverrideApplyWindowsKeyCombinations;
        RemoteDesktop_KeyboardHookMode = profile.RemoteDesktop_KeyboardHookMode;
        RemoteDesktop_OverrideRedirectClipboard = profile.RemoteDesktop_OverrideRedirectClipboard;
        RemoteDesktop_RedirectClipboard = profile.RemoteDesktop_RedirectClipboard;
        RemoteDesktop_OverrideRedirectDevices = profile.RemoteDesktop_OverrideRedirectDevices;
        RemoteDesktop_RedirectDevices = profile.RemoteDesktop_RedirectDevices;
        RemoteDesktop_OverrideRedirectDrives = profile.RemoteDesktop_OverrideRedirectDrives;
        RemoteDesktop_RedirectDrives = profile.RemoteDesktop_RedirectDrives;
        RemoteDesktop_OverrideRedirectPorts = profile.RemoteDesktop_OverrideRedirectPorts;
        RemoteDesktop_RedirectPorts = profile.RemoteDesktop_RedirectPorts;
        RemoteDesktop_OverrideRedirectSmartcards = profile.RemoteDesktop_OverrideRedirectSmartcards;
        RemoteDesktop_RedirectSmartCards = profile.RemoteDesktop_RedirectSmartCards;
        RemoteDesktop_OverrideRedirectPrinters = profile.RemoteDesktop_OverrideRedirectPrinters;
        RemoteDesktop_RedirectPrinters = profile.RemoteDesktop_RedirectPrinters;
        RemoteDesktop_OverridePersistentBitmapCaching = profile.RemoteDesktop_OverridePersistentBitmapCaching;
        RemoteDesktop_PersistentBitmapCaching = profile.RemoteDesktop_PersistentBitmapCaching;
        RemoteDesktop_OverrideReconnectIfTheConnectionIsDropped =
            profile.RemoteDesktop_OverrideReconnectIfTheConnectionIsDropped;
        RemoteDesktop_ReconnectIfTheConnectionIsDropped = profile.RemoteDesktop_ReconnectIfTheConnectionIsDropped;
        RemoteDesktop_OverrideNetworkConnectionType = profile.RemoteDesktop_OverrideNetworkConnectionType;
        RemoteDesktop_NetworkConnectionType = profile.RemoteDesktop_NetworkConnectionType;
        RemoteDesktop_OverrideDesktopBackground = profile.RemoteDesktop_OverrideDesktopBackground;
        RemoteDesktop_DesktopBackground = profile.RemoteDesktop_DesktopBackground;
        RemoteDesktop_OverrideFontSmoothing = profile.RemoteDesktop_OverrideFontSmoothing;
        RemoteDesktop_FontSmoothing = profile.RemoteDesktop_FontSmoothing;
        RemoteDesktop_OverrideDesktopComposition = profile.RemoteDesktop_OverrideDesktopComposition;
        RemoteDesktop_DesktopComposition = profile.RemoteDesktop_DesktopComposition;
        RemoteDesktop_OverrideShowWindowContentsWhileDragging =
            profile.RemoteDesktop_OverrideShowWindowContentsWhileDragging;
        RemoteDesktop_ShowWindowContentsWhileDragging = profile.RemoteDesktop_ShowWindowContentsWhileDragging;
        RemoteDesktop_OverrideMenuAndWindowAnimation = profile.RemoteDesktop_OverrideMenuAndWindowAnimation;
        RemoteDesktop_MenuAndWindowAnimation = profile.RemoteDesktop_MenuAndWindowAnimation;
        RemoteDesktop_OverrideVisualStyles = profile.RemoteDesktop_OverrideVisualStyles;
        RemoteDesktop_VisualStyles = profile.RemoteDesktop_VisualStyles;
    }

    /// <summary>
    ///     Name of the profile.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    ///     Hostname or IP address of the host.
    /// </summary>
    public string Host { get; set; }

    /// <summary>
    ///     Description of the profile.
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    ///     Name of the group. Profiles are grouped based on the name.
    /// </summary>
    public string Group { get; set; }

    /// <summary>
    ///     Tags to classify the profiles and to filter by it.
    /// </summary>
    //[Obsolete("Replaced with TagsList")]
    public string Tags { get; set; }

    /// <summary>
    /// Tags collection to classify the profiles and to filter by it.
    /// </summary>
    public ObservableSetCollection<string> TagsCollection { get; set; } = [];

    /// <summary>
    ///     Import method identifier (e.g. "ActiveDirectory"). Used together with <see cref="ImportSourceId"/>
    ///     for duplicate detection on re-import. Null if the profile was not created by an import.
    /// </summary>
    public ProfileImportSource ImportSource { get; set; }

    /// <summary>
    ///     Stable ID within the import source (e.g. AD objectGUID).
    ///     Null if not applicable or not from an import.
    /// </summary>
    public string ImportSourceId { get; set; }

    /// <summary>
    ///     Dynamic profiles (e.g. AWS) are not save to file.
    /// </summary>
    [XmlIgnore]
    public bool IsDynamic { get; set; }

    public bool RemoteDesktop_Enabled { get; set; }
    public bool RemoteDesktop_InheritHost { get; set; } = true;
    public string RemoteDesktop_Host { get; set; }
    public bool RemoteDesktop_UseCredentials { get; set; }
    public string RemoteDesktop_Username { get; set; }
    public string RemoteDesktop_Domain { get; set; }

    [XmlIgnore] public SecureString RemoteDesktop_Password { get; set; }

    public bool RemoteDesktop_AdminSession { get; set; }
    public bool RemoteDesktop_OverrideDisplay { get; set; }
    public bool RemoteDesktop_AdjustScreenAutomatically { get; set; }

    public bool RemoteDesktop_UseCurrentViewSize { get; set; } =
        GlobalStaticConfiguration.RemoteDesktop_UseCurrentViewSize;

    public bool RemoteDesktop_UseFixedScreenSize { get; set; }
    public int RemoteDesktop_ScreenWidth { get; set; } = GlobalStaticConfiguration.RemoteDesktop_ScreenWidth;
    public int RemoteDesktop_ScreenHeight { get; set; } = GlobalStaticConfiguration.RemoteDesktop_ScreenHeight;
    public bool RemoteDesktop_UseCustomScreenSize { get; set; }
    public int RemoteDesktop_CustomScreenWidth { get; set; }
    public int RemoteDesktop_CustomScreenHeight { get; set; }
    public bool RemoteDesktop_OverrideColorDepth { get; set; }
    public int RemoteDesktop_ColorDepth { get; set; } = GlobalStaticConfiguration.RemoteDesktop_ColorDepth;
    public bool RemoteDesktop_OverridePort { get; set; }
    public int RemoteDesktop_Port { get; set; } = GlobalStaticConfiguration.RemoteDesktop_Port;
    public bool RemoteDesktop_OverrideViewOnly { get; set; }
    public bool RemoteDesktop_ViewOnly { get; set; } = GlobalStaticConfiguration.RemoteDesktop_ViewOnly;
    public bool RemoteDesktop_OverrideCredSspSupport { get; set; }
    public bool RemoteDesktop_EnableCredSspSupport { get; set; }
    public bool RemoteDesktop_OverrideAuthenticationLevel { get; set; }

    public uint RemoteDesktop_AuthenticationLevel { get; set; } =
        GlobalStaticConfiguration.RemoteDesktop_AuthenticationLevel;

    public bool RemoteDesktop_OverrideGatewayServer { get; set; }
    public bool RemoteDesktop_EnableGatewayServer { get; set; }
    public string RemoteDesktop_GatewayServerHostname { get; set; }

    public bool RemoteDesktop_GatewayServerBypassLocalAddresses { get; set; } =
        GlobalStaticConfiguration.RemoteDesktop_GatewayServerBypassLocalAddresses;

    public GatewayUserSelectedCredsSource RemoteDesktop_GatewayServerLogonMethod { get; set; } =
        GlobalStaticConfiguration.RemoteDesktop_GatewayServerLogonMethod;

    public bool RemoteDesktop_GatewayServerShareCredentialsWithRemoteComputer { get; set; } =
        GlobalStaticConfiguration.RemoteDesktop_GatewayServerShareCredentialsWithRemoteComputer;

    public bool RemoteDesktop_UseGatewayServerCredentials { get; set; }
    public string RemoteDesktop_GatewayServerUsername { get; set; }
    public string RemoteDesktop_GatewayServerDomain { get; set; }

    [XmlIgnore] public SecureString RemoteDesktop_GatewayServerPassword { get; set; }
    public bool RemoteDesktop_OverrideAudioRedirectionMode { get; set; }

    public AudioRedirectionMode RemoteDesktop_AudioRedirectionMode { get; set; } =
        GlobalStaticConfiguration.RemoteDesktop_AudioRedirectionMode;

    public bool RemoteDesktop_OverrideAudioCaptureRedirectionMode { get; set; }

    public AudioCaptureRedirectionMode RemoteDesktop_AudioCaptureRedirectionMode { get; set; } =
        GlobalStaticConfiguration.RemoteDesktop_AudioCaptureRedirectionMode;

    public bool RemoteDesktop_OverrideApplyWindowsKeyCombinations { get; set; }

    public KeyboardHookMode RemoteDesktop_KeyboardHookMode { get; set; } =
        GlobalStaticConfiguration.RemoteDesktop_KeyboardHookMode;

    public bool RemoteDesktop_OverrideRedirectClipboard { get; set; }
    public bool RemoteDesktop_RedirectClipboard { get; set; } = true;
    public bool RemoteDesktop_OverrideRedirectDevices { get; set; }
    public bool RemoteDesktop_RedirectDevices { get; set; }
    public bool RemoteDesktop_OverrideRedirectDrives { get; set; }
    public bool RemoteDesktop_RedirectDrives { get; set; }
    public bool RemoteDesktop_OverrideRedirectPorts { get; set; }
    public bool RemoteDesktop_RedirectPorts { get; set; }
    public bool RemoteDesktop_OverrideRedirectSmartcards { get; set; }
    public bool RemoteDesktop_RedirectSmartCards { get; set; }
    public bool RemoteDesktop_OverrideRedirectPrinters { get; set; }
    public bool RemoteDesktop_RedirectPrinters { get; set; }
    public bool RemoteDesktop_OverridePersistentBitmapCaching { get; set; }
    public bool RemoteDesktop_PersistentBitmapCaching { get; set; }
    public bool RemoteDesktop_OverrideReconnectIfTheConnectionIsDropped { get; set; }
    public bool RemoteDesktop_ReconnectIfTheConnectionIsDropped { get; set; }
    public bool RemoteDesktop_OverrideNetworkConnectionType { get; set; }
    public NetworkConnectionType RemoteDesktop_NetworkConnectionType { get; set; }
    public bool RemoteDesktop_OverrideDesktopBackground { get; set; }
    public bool RemoteDesktop_DesktopBackground { get; set; }
    public bool RemoteDesktop_OverrideFontSmoothing { get; set; }
    public bool RemoteDesktop_FontSmoothing { get; set; }
    public bool RemoteDesktop_OverrideDesktopComposition { get; set; }
    public bool RemoteDesktop_DesktopComposition { get; set; }
    public bool RemoteDesktop_OverrideShowWindowContentsWhileDragging { get; set; }
    public bool RemoteDesktop_ShowWindowContentsWhileDragging { get; set; }
    public bool RemoteDesktop_OverrideMenuAndWindowAnimation { get; set; }
    public bool RemoteDesktop_MenuAndWindowAnimation { get; set; }
    public bool RemoteDesktop_OverrideVisualStyles { get; set; }
    public bool RemoteDesktop_VisualStyles { get; set; }

    /// <summary>
    ///     Checks if the profile is enabled for an application.
    /// </summary>
    /// <param name="application">Application to check.</param>
    /// <returns>True if the profile is enabled for the application.</returns>
    public bool IsEnabled(ApplicationName application)
    {
        return application switch
        {
            ApplicationName.RemoteDesktop => RemoteDesktop_Enabled,
            _ => false
        };
    }

    /// <summary>
    ///     Gets the target of the profile in an application, e.g. the host, IP range, domain, URL or MAC address.
    /// </summary>
    /// <param name="application">Application to get the target for.</param>
    /// <returns>Target, or null if the application has none.</returns>
    public string GetTarget(ApplicationName application)
    {
        return application switch
        {
            ApplicationName.RemoteDesktop => RemoteDesktop_Host,
            _ => null
        };
    }
}
