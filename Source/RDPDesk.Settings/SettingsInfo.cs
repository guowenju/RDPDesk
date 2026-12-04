using RDPDesk.Controls;
using RDPDesk.Models;
using RDPDesk.Models.Appearance;
using RDPDesk.Models.RemoteDesktop;
using RDPDesk.Utilities;
using RDPDesk.Utilities.ActiveDirectory;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

// ReSharper disable InconsistentNaming
namespace RDPDesk.Settings;
/// <summary>
/// Represents the application settings, user preferences, and configuration data for all supported features and
/// modules. Supports property change notification for data binding and persistence scenarios.
/// </summary>
/// <remarks>The <see cref = "SettingsInfo"/> class provides a centralized container for storing and managing user-configurable
/// options, operational parameters, and history collections for various application modules, such as network tools,
/// remote access, and calculators. It implements the INotifyPropertyChanged interface to enable data binding and
/// automatic UI updates when settings change. Most properties raise the PropertyChanged event when modified, allowing
/// consumers to track changes and persist settings as needed. This class is typically used as the main settings model
/// in applications that require user customization and state management across sessions.</remarks>
public class SettingsInfo : INotifyPropertyChanged
{
    /// <summary>
    /// Occurs when a property value changes.
    /// </summary>
    /// <remarks>This event is typically used to notify subscribers that a property value has been updated. It
    /// is commonly implemented in classes that support data binding or need to signal changes to property
    /// values.</remarks>
    public event PropertyChangedEventHandler PropertyChanged;
    /// <summary>
    /// Helper method to raise the <see cref = "PropertyChanged"/> event.
    /// </summary>
    /// <param name = "propertyName">Name of the property that changed.</param>
    private void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        SettingsChanged = true;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    [JsonIgnore]
    public bool SettingsChanged { get; set; }

    public bool Update_CheckForUpdatesAtStartup
    {
        get;
        set { if (value == field) return; field = value; OnPropertyChanged(); }
    }

    public bool Update_CheckForPreReleases
    {
        get;
        set { if (value == field) return; field = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Version of the settings file. Should be identical to the version of the application.
    /// It is used to determine if the settings file needs to be updated.
    /// </summary>
    public string Version
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// Stores the date of the last backup of the settings file.
    /// </summary>
    public DateTime LastBackup
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = DateTime.MinValue;

    // General
    public ObservableSetCollection<ApplicationInfo> General_ApplicationList
    {
        get;
        set
        {
            if (value == field)
                return;
            UpdateCollectionChanged(field, value);
            field = value;
            OnPropertyChanged();
        }
    } = [];

    public int General_BackgroundJobInterval
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.General_BackgroundJobInterval;

    public int General_HistoryListEntries
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.General_HistoryListEntries;

    // Profile (shared across all tools with a profile panel)
    public bool Profile_ExpandView
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.Profile_ExpandProfileView;

    public double Profile_Width
    {
        get;
        set
        {
            if (Math.Abs(value - field) < GlobalStaticConfiguration.FloatPointFix)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.Profile_DefaultWidthExpanded;

    // Window
    public bool Window_ConfirmClose
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public bool Window_MinimizeInsteadOfTerminating
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public bool Window_MultipleInstances
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public bool Window_MinimizeToTrayInsteadOfTaskbar
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public bool Window_DynamicTabWidth
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public int Window_MaxTabWidth
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.Window_MaxTabWidth;

    // TrayIcon
    public bool TrayIcon_AlwaysShowIcon
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    // SplashScreen
    public bool SplashScreen_Enabled
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.SplashScreen_Enabled;

    // Appearance
    public string Appearance_Theme
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.Appearance_Theme;

    public string Appearance_Accent
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.Appearance_Accent;

    public bool Appearance_UseCustomTheme
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.Appearance_UseCustomTheme;

    public string Appearance_CustomThemeName
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public AccentGlowIntensity Appearance_AccentGlowIntensity
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.Appearance_AccentGlowIntensity;

    public bool Appearance_UseTransparency
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.Appearance_UseTransparency;

    public int Appearance_Transparency
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.Appearance_Transparency;

    public AnimationMode Appearance_Animations
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.Appearance_Animations;

    // Localization
    public string Localization_CultureCode
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public bool Network_ResolveHostnamePreferIPv4
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.Network_ResolveHostnamePreferIPv4;

    // Status
    public bool Status_ShowWindowOnNetworkChange
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.Status_ShowWindowOnNetworkChange;

    public int Status_WindowCloseTime
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.Status_WindowCloseTime;

    // Autostart
    public bool Autostart_StartMinimizedInTray
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    // HotKey
    public bool HotKey_ShowWindowEnabled
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public int HotKey_ShowWindowKey
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.HotKey_ShowWindowKey;

    public int HotKey_ShowWindowModifier
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.HotKey_ShowWindowModifier;

    public bool HotKey_RunCommandEnabled
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public int HotKey_RunCommandKey
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.HotKey_RunCommandKey;

    public int HotKey_RunCommandModifier
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.HotKey_RunCommandModifier;

    // Profiles
    public string Profiles_FolderLocation
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public string Profiles_LastSelected
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// Persisted collapsed/expanded state of profile groups, shared across all tools. Outer key is the
    /// full profile file path, inner key is the group name. Mutated in place by callers - since nested
    /// dictionary mutations don't raise <see cref = "PropertyChanged"/>, callers must explicitly set
    /// <see cref = "SettingsChanged"/> themselves.
    /// </summary>
    public Dictionary<string, Dictionary<string, bool>> Profiles_GroupExpandState
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = [];

    public bool Profiles_IsDailyBackupEnabled
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.Profiles_IsDailyBackupEnabled;

    public int Profiles_MaximumNumberOfBackups
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.Profiles_MaximumNumberOfBackups;

    public string Profiles_ImportActiveDirectorySearchBase
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public string Profiles_ImportActiveDirectoryServer
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public int Profiles_ImportActiveDirectoryPort
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.Profiles_ImportActiveDirectoryUseSsl ? GlobalStaticConfiguration.Profiles_ImportActiveDirectoryPort_Ldaps : GlobalStaticConfiguration.Profiles_ImportActiveDirectoryPort_Ldap;

    public bool Profiles_ImportActiveDirectoryUseSsl
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.Profiles_ImportActiveDirectoryUseSsl;

    public bool Profiles_ImportActiveDirectoryExcludeDisabledAccounts
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.Profiles_ImportActiveDirectoryExcludeDisabledAccounts;

    public ActiveDirectoryAuthenticationMode Profiles_ImportActiveDirectoryAuthMode
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.Profiles_ImportActiveDirectoryAuthMode;

    public string Profiles_ImportActiveDirectoryAdditionalFilter
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public string Profiles_ImportCsvLastFilePath
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    // Settings
    public bool Settings_IsDailyBackupEnabled
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.Settings_IsDailyBackupEnabled;

    public int Settings_MaximumNumberOfBackups
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.Settings_MaximumNumberOfBackups;

    // Application view
    public bool ExpandApplicationView
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    // Run command
    public ObservableCollection<string> RunCommand_History
    {
        get;
        set
        {
            if (value == field)
                return;
            UpdateCollectionChanged(field, value);
            field = value;
            OnPropertyChanged();
        }
    } = [];

    public int RunCommand_HistoryEntries
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.RunCommand_HistoryEntries;

    public bool RunCommand_SuggestClipboard
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public bool RunCommand_ShowKeyHints
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.RunCommand_ShowKeyHints;

    public ObservableCollection<string> RemoteDesktop_HostHistory
    {
        get;
        set
        {
            if (value == field)
                return;
            UpdateCollectionChanged(field, value);
            field = value;
            OnPropertyChanged();
        }
    } = [];

    public bool RemoteDesktop_AdjustScreenAutomatically
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public bool RemoteDesktop_UseCurrentViewSize
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.RemoteDesktop_UseCurrentViewSize;

    public bool RemoteDesktop_UseFixedScreenSize
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public int RemoteDesktop_ScreenWidth
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.RemoteDesktop_ScreenWidth;

    public int RemoteDesktop_ScreenHeight
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.RemoteDesktop_ScreenHeight;

    public bool RemoteDesktop_UseCustomScreenSize
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public int RemoteDesktop_CustomScreenWidth
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public int RemoteDesktop_CustomScreenHeight
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public int RemoteDesktop_ColorDepth
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.RemoteDesktop_ColorDepth;

    public int RemoteDesktop_Port
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.RemoteDesktop_Port;

    public bool RemoteDesktop_ViewOnly
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.RemoteDesktop_ViewOnly;

    public bool RemoteDesktop_EnableCredSspSupport
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.RemoteDesktop_EnableCredSspSupport;

    public uint RemoteDesktop_AuthenticationLevel
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.RemoteDesktop_AuthenticationLevel;

    public bool RemoteDesktop_EnableGatewayServer
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public string RemoteDesktop_GatewayServerHostname
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public bool RemoteDesktop_GatewayServerBypassLocalAddresses
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.RemoteDesktop_GatewayServerBypassLocalAddresses;

    public GatewayUserSelectedCredsSource RemoteDesktop_GatewayServerLogonMethod
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.RemoteDesktop_GatewayServerLogonMethod;

    public bool RemoteDesktop_GatewayServerShareCredentialsWithRemoteComputer
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.RemoteDesktop_GatewayServerShareCredentialsWithRemoteComputer;

    public AudioRedirectionMode RemoteDesktop_AudioRedirectionMode
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.RemoteDesktop_AudioRedirectionMode;

    public AudioCaptureRedirectionMode RemoteDesktop_AudioCaptureRedirectionMode
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.RemoteDesktop_AudioCaptureRedirectionMode;

    public KeyboardHookMode RemoteDesktop_KeyboardHookMode
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.RemoteDesktop_KeyboardHookMode;

    public bool RemoteDesktop_RedirectClipboard
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.RemoteDesktop_RedirectClipboard;

    public bool RemoteDesktop_RedirectDevices
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public bool RemoteDesktop_RedirectDrives
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public bool RemoteDesktop_RedirectPorts
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public bool RemoteDesktop_RedirectSmartCards
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public bool RemoteDesktop_RedirectPrinters
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public bool RemoteDesktop_PersistentBitmapCaching
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public bool RemoteDesktop_ReconnectIfTheConnectionIsDropped
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public NetworkConnectionType RemoteDesktop_NetworkConnectionType
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    } = GlobalStaticConfiguration.RemoteDesktop_NetworkConnectionType;

    public bool RemoteDesktop_DesktopBackground
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public bool RemoteDesktop_FontSmoothing
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public bool RemoteDesktop_DesktopComposition
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public bool RemoteDesktop_ShowWindowContentsWhileDragging
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public bool RemoteDesktop_MenuAndWindowAnimation
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public bool RemoteDesktop_VisualStyles
    {
        get;
        set
        {
            if (value == field)
                return;
            field = value;
            OnPropertyChanged();
        }
    }

    public SettingsInfo()
    {
        // General
        General_ApplicationList.CollectionChanged += CollectionChanged;
        // Run command
        RunCommand_History.CollectionChanged += CollectionChanged;
        // Remote Desktop
        RemoteDesktop_HostHistory.CollectionChanged += CollectionChanged;
    }

    private void CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
        SettingsChanged = true;
    }

    /// <summary>
    /// Moves the <see cref = "CollectionChanged"/> handler from the old to the new collection, if a collection property
    /// is replaced (e.g. when the settings are loaded from the JSON file or a history is rebuilt). Otherwise, changes
    /// to the new collection would not mark the settings as changed and would not be saved.
    /// </summary>
    /// <param name = "oldCollection">Collection that is replaced.</param>
    /// <param name = "newCollection">New collection.</param>
    private void UpdateCollectionChanged(INotifyCollectionChanged oldCollection, INotifyCollectionChanged newCollection)
    {
        if (oldCollection != null)
            oldCollection.CollectionChanged -= CollectionChanged;
        if (newCollection != null)
            newCollection.CollectionChanged += CollectionChanged;
    }
}
