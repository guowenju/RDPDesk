using MahApps.Metro.SimpleChildWindow;
using RDPDesk.Controls;
using RDPDesk.Localization.Resources;
using RDPDesk.Models;
using RDPDesk.Models.RemoteDesktop;
using RDPDesk.Profiles;
using RDPDesk.Settings;
using RDPDesk.Utilities;
using RDPDesk.ViewModels;
using RDPDesk.Views;
using System;
using System.Collections.Generic;
using System.Security;
using System.Threading.Tasks;
using System.Windows;

namespace RDPDesk;
public static class ProfileDialogManager
{
    private static ProfileInfo ParseProfileInfo(ProfileViewModel instance)
    {
        return new ProfileInfo
        {
            Name = instance.Name.Trim(),
            Host = instance.Host.Trim(),
            Description = instance.Description?.Trim(),
            Group = instance.Group.Trim(),
            TagsCollection = new ObservableSetCollection<string>(instance.TagsCollection), // Remote Desktop
            RemoteDesktop_Enabled = instance.RemoteDesktop_Enabled,
            RemoteDesktop_InheritHost = instance.RemoteDesktop_InheritHost,
            RemoteDesktop_Host = instance.RemoteDesktop_InheritHost ? instance.Host?.Trim() : instance.RemoteDesktop_Host?.Trim(),
            RemoteDesktop_UseCredentials = instance.RemoteDesktop_Credentials.UseCredentials,
            RemoteDesktop_Username = instance.RemoteDesktop_Credentials.UsernameToSave,
            RemoteDesktop_Domain = instance.RemoteDesktop_Credentials.DomainToSave,
            RemoteDesktop_Password = instance.RemoteDesktop_Credentials.PasswordToSave,
            RemoteDesktop_AdminSession = instance.RemoteDesktop_AdminSession,
            RemoteDesktop_OverrideDisplay = instance.RemoteDesktop_OverrideDisplay,
            RemoteDesktop_AdjustScreenAutomatically = instance.RemoteDesktop_AdjustScreenAutomatically,
            RemoteDesktop_UseCurrentViewSize = instance.RemoteDesktop_UseCurrentViewSize,
            RemoteDesktop_UseFixedScreenSize = instance.RemoteDesktop_UseFixedScreenSize,
            RemoteDesktop_ScreenWidth = instance.RemoteDesktop_ScreenWidth,
            RemoteDesktop_ScreenHeight = instance.RemoteDesktop_ScreenHeight,
            RemoteDesktop_UseCustomScreenSize = instance.RemoteDesktop_UseCustomScreenSize,
            RemoteDesktop_CustomScreenWidth = int.Parse(instance.RemoteDesktop_CustomScreenWidth),
            RemoteDesktop_CustomScreenHeight = int.Parse(instance.RemoteDesktop_CustomScreenHeight),
            RemoteDesktop_OverrideColorDepth = instance.RemoteDesktop_OverrideColorDepth,
            RemoteDesktop_ColorDepth = instance.RemoteDesktop_SelectedColorDepth,
            RemoteDesktop_OverridePort = instance.RemoteDesktop_OverridePort,
            RemoteDesktop_Port = instance.RemoteDesktop_Port,
            RemoteDesktop_OverrideViewOnly = instance.RemoteDesktop_OverrideViewOnly,
            RemoteDesktop_ViewOnly = instance.RemoteDesktop_ViewOnly,
            RemoteDesktop_OverrideCredSspSupport = instance.RemoteDesktop_OverrideCredSspSupport,
            RemoteDesktop_EnableCredSspSupport = instance.RemoteDesktop_EnableCredSspSupport,
            RemoteDesktop_OverrideAuthenticationLevel = instance.RemoteDesktop_OverrideAuthenticationLevel,
            RemoteDesktop_AuthenticationLevel = instance.RemoteDesktop_AuthenticationLevel,
            RemoteDesktop_OverrideGatewayServer = instance.RemoteDesktop_OverrideGatewayServer,
            RemoteDesktop_EnableGatewayServer = instance.RemoteDesktop_EnableGatewayServer,
            RemoteDesktop_GatewayServerHostname = instance.RemoteDesktop_GatewayServerHostname,
            RemoteDesktop_GatewayServerBypassLocalAddresses = instance.RemoteDesktop_GatewayServerBypassLocalAddresses,
            RemoteDesktop_GatewayServerLogonMethod = instance.RemoteDesktop_GatewayServerLogonMethod,
            RemoteDesktop_GatewayServerShareCredentialsWithRemoteComputer = instance.RemoteDesktop_GatewayServerShareCredentialsWithRemoteComputer,
            RemoteDesktop_UseGatewayServerCredentials = instance.RemoteDesktop_UseGatewayServerCredentials,
            RemoteDesktop_GatewayServerUsername = instance.RemoteDesktop_EnableGatewayServer && Equals(instance.RemoteDesktop_GatewayServerLogonMethod, GatewayUserSelectedCredsSource.Userpass) && instance.RemoteDesktop_UseGatewayServerCredentials ? instance.RemoteDesktop_GatewayServerUsername : string.Empty,
            RemoteDesktop_GatewayServerDomain = instance.RemoteDesktop_EnableGatewayServer && Equals(instance.RemoteDesktop_GatewayServerLogonMethod, GatewayUserSelectedCredsSource.Userpass) && instance.RemoteDesktop_UseGatewayServerCredentials ? instance.RemoteDesktop_GatewayServerDomain : string.Empty,
            RemoteDesktop_GatewayServerPassword = instance.RemoteDesktop_EnableGatewayServer && Equals(instance.RemoteDesktop_GatewayServerLogonMethod, GatewayUserSelectedCredsSource.Userpass) && instance.RemoteDesktop_UseGatewayServerCredentials ? instance.RemoteDesktop_GatewayServerPassword : new SecureString(),
            RemoteDesktop_OverrideAudioRedirectionMode = instance.RemoteDesktop_OverrideAudioRedirectionMode,
            RemoteDesktop_AudioRedirectionMode = instance.RemoteDesktop_AudioRedirectionMode,
            RemoteDesktop_OverrideAudioCaptureRedirectionMode = instance.RemoteDesktop_OverrideAudioCaptureRedirectionMode,
            RemoteDesktop_AudioCaptureRedirectionMode = instance.RemoteDesktop_AudioCaptureRedirectionMode,
            RemoteDesktop_OverrideApplyWindowsKeyCombinations = instance.RemoteDesktop_OverrideApplyWindowsKeyCombinations,
            RemoteDesktop_KeyboardHookMode = instance.RemoteDesktop_KeyboardHookMode,
            RemoteDesktop_OverrideRedirectClipboard = instance.RemoteDesktop_OverrideRedirectClipboard,
            RemoteDesktop_RedirectClipboard = instance.RemoteDesktop_RedirectClipboard,
            RemoteDesktop_OverrideRedirectDevices = instance.RemoteDesktop_OverrideRedirectDevices,
            RemoteDesktop_RedirectDevices = instance.RemoteDesktop_RedirectDevices,
            RemoteDesktop_OverrideRedirectDrives = instance.RemoteDesktop_OverrideRedirectDrives,
            RemoteDesktop_RedirectDrives = instance.RemoteDesktop_RedirectDrives,
            RemoteDesktop_OverrideRedirectPorts = instance.RemoteDesktop_OverrideRedirectPorts,
            RemoteDesktop_RedirectPorts = instance.RemoteDesktop_RedirectPorts,
            RemoteDesktop_OverrideRedirectSmartcards = instance.RemoteDesktop_OverrideRedirectSmartcards,
            RemoteDesktop_RedirectSmartCards = instance.RemoteDesktop_RedirectSmartCards,
            RemoteDesktop_OverrideRedirectPrinters = instance.RemoteDesktop_OverrideRedirectPrinters,
            RemoteDesktop_RedirectPrinters = instance.RemoteDesktop_RedirectPrinters,
            RemoteDesktop_OverridePersistentBitmapCaching = instance.RemoteDesktop_OverridePersistentBitmapCaching,
            RemoteDesktop_PersistentBitmapCaching = instance.RemoteDesktop_PersistentBitmapCaching,
            RemoteDesktop_OverrideReconnectIfTheConnectionIsDropped = instance.RemoteDesktop_OverrideReconnectIfTheConnectionIsDropped,
            RemoteDesktop_ReconnectIfTheConnectionIsDropped = instance.RemoteDesktop_ReconnectIfTheConnectionIsDropped,
            RemoteDesktop_OverrideNetworkConnectionType = instance.RemoteDesktop_OverrideNetworkConnectionType,
            RemoteDesktop_NetworkConnectionType = instance.RemoteDesktop_NetworkConnectionType,
            RemoteDesktop_DesktopBackground = instance.RemoteDesktop_DesktopBackground,
            RemoteDesktop_FontSmoothing = instance.RemoteDesktop_FontSmoothing,
            RemoteDesktop_DesktopComposition = instance.RemoteDesktop_DesktopComposition,
            RemoteDesktop_ShowWindowContentsWhileDragging = instance.RemoteDesktop_ShowWindowContentsWhileDragging,
            RemoteDesktop_MenuAndWindowAnimation = instance.RemoteDesktop_MenuAndWindowAnimation,
            RemoteDesktop_VisualStyles = instance.RemoteDesktop_VisualStyles
        };
    }

    private static GroupInfo ParseGroupInfo(GroupViewModel instance)
    {
        var profiles = instance.Group.Profiles;
        var name = instance.Name.Trim();
        // Update group in profiles - also if only the case changed (e.g. "servers" -> "Servers"), groups are looked up
        // case-sensitive (see ProfileManager.GetGroupByName)
        if (profiles.Count > 0)
            if (!string.IsNullOrEmpty(instance.Group.Name) && !string.Equals(instance.Group.Name, name, StringComparison.Ordinal))
                foreach (var profile in profiles)
                    profile.Group = name;
        return new GroupInfo
        {
            Name = name,
            Description = instance.Description?.Trim(),
            Profiles = profiles, // Remote Desktop
            RemoteDesktop_UseCredentials = instance.RemoteDesktop_Credentials.UseCredentials,
            RemoteDesktop_Username = instance.RemoteDesktop_Credentials.UsernameToSave,
            RemoteDesktop_Domain = instance.RemoteDesktop_Credentials.DomainToSave,
            RemoteDesktop_Password = instance.RemoteDesktop_Credentials.PasswordToSave,
            RemoteDesktop_AdminSession = instance.RemoteDesktop_AdminSession,
            RemoteDesktop_OverrideDisplay = instance.RemoteDesktop_OverrideDisplay,
            RemoteDesktop_AdjustScreenAutomatically = instance.RemoteDesktop_AdjustScreenAutomatically,
            RemoteDesktop_UseCurrentViewSize = instance.RemoteDesktop_UseCurrentViewSize,
            RemoteDesktop_UseFixedScreenSize = instance.RemoteDesktop_UseFixedScreenSize,
            RemoteDesktop_ScreenWidth = instance.RemoteDesktop_ScreenWidth,
            RemoteDesktop_ScreenHeight = instance.RemoteDesktop_ScreenHeight,
            RemoteDesktop_UseCustomScreenSize = instance.RemoteDesktop_UseCustomScreenSize,
            RemoteDesktop_CustomScreenWidth = int.Parse(instance.RemoteDesktop_CustomScreenWidth),
            RemoteDesktop_CustomScreenHeight = int.Parse(instance.RemoteDesktop_CustomScreenHeight),
            RemoteDesktop_OverrideColorDepth = instance.RemoteDesktop_OverrideColorDepth,
            RemoteDesktop_ColorDepth = instance.RemoteDesktop_SelectedColorDepth,
            RemoteDesktop_OverridePort = instance.RemoteDesktop_OverridePort,
            RemoteDesktop_Port = instance.RemoteDesktop_Port,
            RemoteDesktop_OverrideViewOnly = instance.RemoteDesktop_OverrideViewOnly,
            RemoteDesktop_ViewOnly = instance.RemoteDesktop_ViewOnly,
            RemoteDesktop_OverrideCredSspSupport = instance.RemoteDesktop_OverrideCredSspSupport,
            RemoteDesktop_EnableCredSspSupport = instance.RemoteDesktop_EnableCredSspSupport,
            RemoteDesktop_OverrideAuthenticationLevel = instance.RemoteDesktop_OverrideAuthenticationLevel,
            RemoteDesktop_AuthenticationLevel = instance.RemoteDesktop_AuthenticationLevel,
            RemoteDesktop_OverrideGatewayServer = instance.RemoteDesktop_OverrideGatewayServer,
            RemoteDesktop_EnableGatewayServer = instance.RemoteDesktop_EnableGatewayServer,
            RemoteDesktop_GatewayServerHostname = instance.RemoteDesktop_GatewayServerHostname,
            RemoteDesktop_GatewayServerBypassLocalAddresses = instance.RemoteDesktop_GatewayServerBypassLocalAddresses,
            RemoteDesktop_GatewayServerLogonMethod = instance.RemoteDesktop_GatewayServerLogonMethod,
            RemoteDesktop_GatewayServerShareCredentialsWithRemoteComputer = instance.RemoteDesktop_GatewayServerShareCredentialsWithRemoteComputer,
            RemoteDesktop_UseGatewayServerCredentials = instance.RemoteDesktop_UseGatewayServerCredentials,
            RemoteDesktop_GatewayServerUsername = instance.RemoteDesktop_EnableGatewayServer && Equals(instance.RemoteDesktop_GatewayServerLogonMethod, GatewayUserSelectedCredsSource.Userpass) && instance.RemoteDesktop_UseGatewayServerCredentials ? instance.RemoteDesktop_GatewayServerUsername : string.Empty,
            RemoteDesktop_GatewayServerDomain = instance.RemoteDesktop_EnableGatewayServer && Equals(instance.RemoteDesktop_GatewayServerLogonMethod, GatewayUserSelectedCredsSource.Userpass) && instance.RemoteDesktop_UseGatewayServerCredentials ? instance.RemoteDesktop_GatewayServerDomain : string.Empty,
            RemoteDesktop_GatewayServerPassword = instance.RemoteDesktop_EnableGatewayServer && Equals(instance.RemoteDesktop_GatewayServerLogonMethod, GatewayUserSelectedCredsSource.Userpass) && instance.RemoteDesktop_UseGatewayServerCredentials ? instance.RemoteDesktop_GatewayServerPassword : new SecureString(),
            RemoteDesktop_OverrideAudioRedirectionMode = instance.RemoteDesktop_OverrideAudioRedirectionMode,
            RemoteDesktop_AudioRedirectionMode = instance.RemoteDesktop_AudioRedirectionMode,
            RemoteDesktop_OverrideAudioCaptureRedirectionMode = instance.RemoteDesktop_OverrideAudioCaptureRedirectionMode,
            RemoteDesktop_AudioCaptureRedirectionMode = instance.RemoteDesktop_AudioCaptureRedirectionMode,
            RemoteDesktop_OverrideApplyWindowsKeyCombinations = instance.RemoteDesktop_OverrideApplyWindowsKeyCombinations,
            RemoteDesktop_KeyboardHookMode = instance.RemoteDesktop_KeyboardHookMode,
            RemoteDesktop_OverrideRedirectClipboard = instance.RemoteDesktop_OverrideRedirectClipboard,
            RemoteDesktop_RedirectClipboard = instance.RemoteDesktop_RedirectClipboard,
            RemoteDesktop_OverrideRedirectDevices = instance.RemoteDesktop_OverrideRedirectDevices,
            RemoteDesktop_RedirectDevices = instance.RemoteDesktop_RedirectDevices,
            RemoteDesktop_OverrideRedirectDrives = instance.RemoteDesktop_OverrideRedirectDrives,
            RemoteDesktop_RedirectDrives = instance.RemoteDesktop_RedirectDrives,
            RemoteDesktop_OverrideRedirectPorts = instance.RemoteDesktop_OverrideRedirectPorts,
            RemoteDesktop_RedirectPorts = instance.RemoteDesktop_RedirectPorts,
            RemoteDesktop_OverrideRedirectSmartcards = instance.RemoteDesktop_OverrideRedirectSmartcards,
            RemoteDesktop_RedirectSmartCards = instance.RemoteDesktop_RedirectSmartCards,
            RemoteDesktop_OverrideRedirectPrinters = instance.RemoteDesktop_OverrideRedirectPrinters,
            RemoteDesktop_RedirectPrinters = instance.RemoteDesktop_RedirectPrinters,
            RemoteDesktop_OverridePersistentBitmapCaching = instance.RemoteDesktop_OverridePersistentBitmapCaching,
            RemoteDesktop_PersistentBitmapCaching = instance.RemoteDesktop_PersistentBitmapCaching,
            RemoteDesktop_OverrideReconnectIfTheConnectionIsDropped = instance.RemoteDesktop_OverrideReconnectIfTheConnectionIsDropped,
            RemoteDesktop_ReconnectIfTheConnectionIsDropped = instance.RemoteDesktop_ReconnectIfTheConnectionIsDropped,
            RemoteDesktop_OverrideNetworkConnectionType = instance.RemoteDesktop_OverrideNetworkConnectionType,
            RemoteDesktop_NetworkConnectionType = instance.RemoteDesktop_NetworkConnectionType,
            RemoteDesktop_DesktopBackground = instance.RemoteDesktop_DesktopBackground,
            RemoteDesktop_FontSmoothing = instance.RemoteDesktop_FontSmoothing,
            RemoteDesktop_DesktopComposition = instance.RemoteDesktop_DesktopComposition,
            RemoteDesktop_ShowWindowContentsWhileDragging = instance.RemoteDesktop_ShowWindowContentsWhileDragging,
            RemoteDesktop_MenuAndWindowAnimation = instance.RemoteDesktop_MenuAndWindowAnimation,
            RemoteDesktop_VisualStyles = instance.RemoteDesktop_VisualStyles
        };
    }

    public static Task ShowAddProfileDialog(Window parentWindow, IProfileManagerMinimal viewModel, ProfileInfo profile = null, string group = null, ApplicationName applicationName = ApplicationName.RemoteDesktop)
    {
        var childWindow = new ProfileChildWindow(parentWindow);
        void CloseChild()
        {
            childWindow.IsOpen = false;
            Settings.ConfigurationManager.Current.IsChildWindowOpen = false;
            viewModel.OnProfileManagerDialogClose();
        }

        ProfileViewModel childWindowViewModel = new(instance =>
        {
            CloseChild();
            ProfileManager.AddProfile(ParseProfileInfo(instance));
        }, _ => CloseChild(), ProfileManager.GetGroupNames(), group, ProfileEditMode.Add, profile, applicationName);
        childWindow.Title = Strings.AddProfile;
        childWindow.DataContext = childWindowViewModel;
        viewModel.OnProfileManagerDialogOpen();
        Settings.ConfigurationManager.Current.IsChildWindowOpen = true;
        return parentWindow.ShowChildWindowAsync(childWindow);
    }

    public static Task ShowEditProfileDialog(Window parentWindow, IProfileManagerMinimal viewModel, ProfileInfo profile)
    {
        var childWindow = new ProfileChildWindow(parentWindow);
        void CloseChild()
        {
            childWindow.IsOpen = false;
            Settings.ConfigurationManager.Current.IsChildWindowOpen = false;
            viewModel.OnProfileManagerDialogClose();
        }

        ProfileViewModel childWindowViewModel = new(instance =>
        {
            CloseChild();
            ProfileManager.ReplaceProfile(profile, ParseProfileInfo(instance));
        }, _ => CloseChild(), ProfileManager.GetGroupNames(), profile.Group, ProfileEditMode.Edit, profile);
        childWindow.Title = Strings.EditProfile;
        childWindow.DataContext = childWindowViewModel;
        viewModel.OnProfileManagerDialogOpen();
        Settings.ConfigurationManager.Current.IsChildWindowOpen = true;
        return parentWindow.ShowChildWindowAsync(childWindow);
    }

    public static Task ShowCopyAsProfileDialog(Window parentWindow, IProfileManagerMinimal viewModel, ProfileInfo profile)
    {
        var childWindow = new ProfileChildWindow(parentWindow);
        void CloseChild()
        {
            childWindow.IsOpen = false;
            Settings.ConfigurationManager.Current.IsChildWindowOpen = false;
            viewModel.OnProfileManagerDialogClose();
        }

        ProfileViewModel childWindowViewModel = new(instance =>
        {
            CloseChild();
            ProfileManager.AddProfile(ParseProfileInfo(instance));
        }, _ => CloseChild(), ProfileManager.GetGroupNames(), profile.Group, ProfileEditMode.Copy, profile);
        childWindow.Title = Strings.CopyProfile;
        childWindow.DataContext = childWindowViewModel;
        viewModel.OnProfileManagerDialogOpen();
        Settings.ConfigurationManager.Current.IsChildWindowOpen = true;
        return parentWindow.ShowChildWindowAsync(childWindow);
    }

    public static async Task ShowDeleteProfileDialog(Window parentWindow, IProfileManagerMinimal viewModel, IList<ProfileInfo> profiles)
    {
        viewModel.OnProfileManagerDialogOpen();
        var result = await DialogHelper.ShowConfirmationMessageAsync(parentWindow, profiles.Count == 1 ? Strings.DeleteProfile : Strings.DeleteProfiles, profiles.Count == 1 ? Strings.DeleteProfileMessage : Strings.DeleteProfilesMessage, ChildWindowIcon.Info, Strings.Delete);
        viewModel.OnProfileManagerDialogClose();
        if (!result)
            return;
        ProfileManager.RemoveProfiles(profiles);
    }

    public static Task ShowImportProfilesDialog(Window parentWindow, IProfileManagerMinimal viewModel, string targetGroup)
    {
        var childWindow = new ImportProfilesChildWindow();
        void CloseChild()
        {
            childWindow.IsOpen = false;
            Settings.ConfigurationManager.Current.IsChildWindowOpen = false;
            viewModel.OnProfileManagerDialogClose();
        }

        var childWindowViewModel = new ImportProfilesViewModel(instance =>
        {
            CloseChild();
            switch (instance.SelectedMethod.Method)
            {
                case ProfileImportSource.ActiveDirectory:
                    _ = ShowSearchAdComputersDialog(parentWindow, viewModel, targetGroup, previousState: null);
                    break;
                case ProfileImportSource.Csv:
                    _ = ShowImportCsvFileDialog(parentWindow, viewModel, targetGroup, previousState: null);
                    break;
            }
        }, _ => CloseChild());
        childWindow.Title = Strings.ImportProfiles;
        childWindow.DataContext = childWindowViewModel;
        viewModel.OnProfileManagerDialogOpen();
        Settings.ConfigurationManager.Current.IsChildWindowOpen = true;
        return parentWindow.ShowChildWindowAsync(childWindow);
    }

    private static Task ShowSearchAdComputersDialog(Window parentWindow, IProfileManagerMinimal viewModel, string targetGroup, ImportAdComputersViewModel previousState)
    {
        var childWindow = new ImportAdComputersChildWindow(parentWindow);
        void CloseChild()
        {
            childWindow.IsOpen = false;
            Settings.ConfigurationManager.Current.IsChildWindowOpen = false;
            viewModel.OnProfileManagerDialogClose();
        }

        var childWindowViewModel = new ImportAdComputersViewModel((candidates, searchViewModel) =>
        {
            CloseChild();
            _ = ShowImportProfilesResultDialog(parentWindow, viewModel, targetGroup, candidates, ProfileImportSource.ActiveDirectory, Strings.ImportProfiles_Source_ActiveDirectory, backToSourceCallback: () => _ = ShowSearchAdComputersDialog(parentWindow, viewModel, targetGroup, searchViewModel));
        }, CloseChild, previousState);
        childWindow.Title = Strings.ImportComputersFromActiveDirectory;
        childWindow.DataContext = childWindowViewModel;
        viewModel.OnProfileManagerDialogOpen();
        Settings.ConfigurationManager.Current.IsChildWindowOpen = true;
        return parentWindow.ShowChildWindowAsync(childWindow);
    }

    private static Task ShowImportCsvFileDialog(Window parentWindow, IProfileManagerMinimal viewModel, string targetGroup, ImportCsvFileViewModel previousState)
    {
        var childWindow = new ImportCsvFileChildWindow();
        void CloseChild()
        {
            childWindow.IsOpen = false;
            Settings.ConfigurationManager.Current.IsChildWindowOpen = false;
            viewModel.OnProfileManagerDialogClose();
        }

        var childWindowViewModel = new ImportCsvFileViewModel((candidates, csvViewModel) =>
        {
            CloseChild();
            _ = ShowImportProfilesResultDialog(parentWindow, viewModel, targetGroup, candidates, ProfileImportSource.Csv, Strings.ImportProfiles_Source_Csv, backToSourceCallback: () => _ = ShowImportCsvFileDialog(parentWindow, viewModel, targetGroup, csvViewModel));
        }, CloseChild, previousState);
        childWindow.Title = Strings.ImportProfilesFromCsvFile;
        childWindow.DataContext = childWindowViewModel;
        viewModel.OnProfileManagerDialogOpen();
        Settings.ConfigurationManager.Current.IsChildWindowOpen = true;
        return parentWindow.ShowChildWindowAsync(childWindow);
    }

    private static Task ShowImportProfilesResultDialog(Window parentWindow, IProfileManagerMinimal viewModel, string targetGroup, IReadOnlyList<ProfileImportCandidate> candidates, ProfileImportSource importSource, string sourceLabel, Action backToSourceCallback)
    {
        var childWindow = new ImportProfilesResultChildWindow(parentWindow);
        void CloseChild()
        {
            childWindow.IsOpen = false;
            Settings.ConfigurationManager.Current.IsChildWindowOpen = false;
            viewModel.OnProfileManagerDialogClose();
        }

        async void ShowSummary(int imported, int skippedDuplicates, int skippedNoHost)
        {
            CloseChild();
            Settings.ConfigurationManager.OnDialogOpen();
            await DialogHelper.ShowMessageAsync(parentWindow, Strings.ImportResults, string.Format(Strings.ProfileImportSummary, imported, skippedDuplicates, skippedNoHost));
            Settings.ConfigurationManager.OnDialogClose();
        }

        var childWindowViewModel = new ImportProfilesResultViewModel(candidates, importSource, targetGroup, backCallback: () =>
        {
            CloseChild();
            backToSourceCallback();
        }, cancelCallback: CloseChild, completedCallback: ShowSummary);
        childWindow.Title = $"{Strings.ImportResults} - {string.Format(Strings.ImportResultsHeader, sourceLabel, candidates.Count)}";
        childWindow.DataContext = childWindowViewModel;
        viewModel.OnProfileManagerDialogOpen();
        Settings.ConfigurationManager.Current.IsChildWindowOpen = true;
        return parentWindow.ShowChildWindowAsync(childWindow);
    }

    public static Task ShowAddGroupDialog(Window parentWindow, IProfileManagerMinimal viewModel)
    {
        var childWindow = new GroupChildWindow(parentWindow);
        void CloseChild()
        {
            childWindow.IsOpen = false;
            Settings.ConfigurationManager.Current.IsChildWindowOpen = false;
            viewModel.OnProfileManagerDialogClose();
        }

        GroupViewModel childWindowViewModel = new(instance =>
        {
            CloseChild();
            ProfileManager.AddGroup(ParseGroupInfo(instance));
        }, _ => CloseChild(), ProfileManager.GetGroupNames());
        childWindow.Title = Strings.AddGroup;
        childWindow.DataContext = childWindowViewModel;
        viewModel.OnProfileManagerDialogOpen();
        Settings.ConfigurationManager.Current.IsChildWindowOpen = true;
        return parentWindow.ShowChildWindowAsync(childWindow);
    }

    public static Task ShowEditGroupDialog(Window parentWindow, IProfileManagerMinimal viewModel, GroupInfo group)
    {
        var childWindow = new GroupChildWindow(parentWindow);
        void CloseChild()
        {
            childWindow.IsOpen = false;
            Settings.ConfigurationManager.Current.IsChildWindowOpen = false;
            viewModel.OnProfileManagerDialogClose();
        }

        GroupViewModel childWindowViewModel = new(instance =>
        {
            CloseChild();
            ProfileManager.ReplaceGroup(group, ParseGroupInfo(instance));
        }, _ => CloseChild(), ProfileManager.GetGroupNames(), GroupEditMode.Edit, group);
        childWindow.Title = Strings.EditGroup;
        childWindow.DataContext = childWindowViewModel;
        viewModel.OnProfileManagerDialogOpen();
        Settings.ConfigurationManager.Current.IsChildWindowOpen = true;
        return parentWindow.ShowChildWindowAsync(childWindow);
    }

    public static async Task ShowDeleteGroupDialog(Window parentWindow, IProfileManagerMinimal viewModel, GroupInfo group)
    {
        viewModel.OnProfileManagerDialogOpen();
        var result = await DialogHelper.ShowConfirmationMessageAsync(parentWindow, Strings.DeleteGroup, Strings.DeleteGroupMessage, ChildWindowIcon.Info, Strings.Delete);
        viewModel.OnProfileManagerDialogClose();
        if (!result)
            return;
        ProfileManager.RemoveGroup(group);
    }
}
