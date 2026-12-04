using log4net;
using MahApps.Metro.SimpleChildWindow;
using RDPDesk.Controls;
using RDPDesk.Localization;
using RDPDesk.Localization.Resources;
using RDPDesk.Models;
using RDPDesk.Profiles;
using RDPDesk.Settings;
using RDPDesk.Utilities;
using RDPDesk.Utilities.WPF;
using RDPDesk.ViewModels;
using RDPDesk.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Threading;
using Application = System.Windows.Application;
using ContextMenu = System.Windows.Controls.ContextMenu;
using MouseEventArgs = System.Windows.Forms.MouseEventArgs;

namespace RDPDesk;

public sealed partial class MainWindow : INotifyPropertyChanged
{
    #region Events

    private void SettingsManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            // Show restart required note for some settings
            case nameof(SettingsInfo.Localization_CultureCode):
                IsRestartRequired = true;

                break;

            // Change the transparency of the main window and the windows of dragged-out tabs
            case nameof(SettingsInfo.Appearance_UseTransparency):
            case nameof(SettingsInfo.Appearance_Transparency):
                foreach (var window in Application.Current.Windows.OfType<Window>()
                             .Where(x => x is MainWindow or DragablzTabHostWindow))
                    WindowTransparencyHelper.Apply(window, AppearanceManager.WindowTransparency);

                break;

            // Update TrayIcon if changed in the settings
            case nameof(SettingsInfo.TrayIcon_AlwaysShowIcon):
                if (SettingsManager.Current.TrayIcon_AlwaysShowIcon && _notifyIcon == null)
                    InitNotifyIcon();

                if (_notifyIcon != null)
                    _notifyIcon.Visible = SettingsManager.Current.TrayIcon_AlwaysShowIcon;

                break;

        }
    }

    #endregion

    #region Bugfixes

    private void ScrollViewer_ManipulationBoundaryFeedback(object sender, ManipulationBoundaryFeedbackEventArgs e)
    {
        e.Handled = true;
    }

    #endregion

    #region PropertyChangedEventHandler

    public event PropertyChangedEventHandler PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    #endregion

    #region Variables

    private static readonly ILog Log = LogManager.GetLogger(typeof(MainWindow));

    public UpdateViewModel Updates => UpdateViewModel.Current;

    private NotifyIcon _notifyIcon;

    private readonly bool _isLoading;
    private bool _isProfileFilesLoading;
    private bool _isProfileFileUpdating;
    private bool _isApplicationViewLoading;

    private bool _isInTray;
    private bool _isClosing;

    public bool ApplicationViewIsExpanded
    {
        get;
        set
        {
            if (value == field)
                return;

            if (!_isLoading)
                SettingsManager.Current.ExpandApplicationView = value;

            if (!value)
                ClearSearchOnApplicationListMinimize();

            field = value;
            OnPropertyChanged();
        }
    }

    public bool TextBoxApplicationSearchIsFocused
    {
        get;
        set
        {
            if (value == field)
                return;

            if (!value)
                ClearSearchOnApplicationListMinimize();

            field = value;
            OnPropertyChanged();
        }
    }

    public bool ApplicationViewIsOpen
    {
        get;
        set
        {
            if (value == field)
                return;

            if (!value)
                ClearSearchOnApplicationListMinimize();

            field = value;
            OnPropertyChanged();
        }
    }

    public bool ApplicationViewIsMouseOver
    {
        get;
        set
        {
            if (value == field)
                return;

            if (!value)
                ClearSearchOnApplicationListMinimize();

            field = value;
            OnPropertyChanged();
        }
    }

    public ICollectionView Applications
    {
        get;
        private set
        {
            if (value == field)
                return;

            field = value;
            OnPropertyChanged();
        }
    }

    public ApplicationInfo SelectedApplication
    {
        get;
        set
        {
            // Do not change the application view if the application view is loading
            if (_isApplicationViewLoading)
                return;

            // Should only be null if we try to re-set the selected application via search
            if (value == null && !_applicationViewIsEmpty)
                return;

            // Don't update the application view if the application is the same
            if (Equals(value, field))
                return;

            if (value != null && !_applicationViewIsEmpty)
            {
                // Hide the old application view
                if (field != null)
                    OnApplicationViewHide(field.Name);

                // Show the new application view
                OnApplicationViewVisible(value.Name);

                // Store the last selected application name
                ConfigurationManager.Current.CurrentApplication = value.Name;
            }

            field = value;
            OnPropertyChanged();
        }
    }

    private ApplicationInfo _previousSelectedApplication;

    private bool _applicationViewIsEmpty;

    public string ApplicationSearch
    {
        get;
        set
        {
            if (value == field)
                return;

            field = value;

            // Store the current selected application name
            if (SelectedApplication != null)
                _previousSelectedApplication = SelectedApplication;

            // Refresh (apply filter)
            Applications.Refresh();

            if (Applications.IsEmpty)
            {
                _applicationViewIsEmpty = true;
            }
            else if (_applicationViewIsEmpty) // Not empty anymore
            {
                SelectedApplication = null;

                // Try to select the last selected application, otherwise select the first one
                SelectedApplication = Applications.Cast<ApplicationInfo>()
                                          .FirstOrDefault(x => x.Name == _previousSelectedApplication.Name) ??
                                      Applications.Cast<ApplicationInfo>().FirstOrDefault();

                _applicationViewIsEmpty = false;
            }

            OnPropertyChanged();
        }
    } = string.Empty;

    private SettingsView _settingsView;

    public bool SettingsViewIsOpen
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

    public bool IsRestartRequired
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

    public ICollectionView ProfileFiles
    {
        get;
        private set
        {
            if (value == field)
                return;

            field = value;
            OnPropertyChanged();
        }
    }

    public ProfileFileInfo SelectedProfileFile
    {
        get;
        set
        {
            if (_isProfileFilesLoading)
                return;

            if (value != null && value.Equals(field))
                return;

            field = value;

            if (value != null)
            {
                if (!_isProfileFileUpdating)
                    LoadProfile(value);

                ConfigurationManager.Current.ProfileManagerShowUnlock = value.IsEncrypted && !value.IsPasswordValid;
                SettingsManager.Current.Profiles_LastSelected = value.Name;
            }

            OnPropertyChanged();
        }
    }

    public bool IsProfileFileDropDownOpened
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

    #endregion

    #region Constructor, window load and close events

    public MainWindow()
    {
        _isLoading = true;

        InitializeComponent();
        DataContext = this;

        if (CommandLineManager.Current.Screenshot)
            ConfigureScreenshotMode();

        // Language metadata
        LanguageProperty.OverrideMetadata(typeof(FrameworkElement),
            new FrameworkPropertyMetadata(
                XmlLanguage.GetLanguage(LocalizationManager.GetInstance().Culture.IetfLanguageTag)));

        // Load and change appearance
        AppearanceManager.Load();

        // Set window title
        Title = $"RDPDesk {AssemblyManager.Current.Version}";

        // Register navigation requests (e.g. from the run command or other applications)
        SettingsManager.Current.PropertyChanged += SettingsManager_PropertyChanged;

        NavigationManager.ApplicationRequested += NavigationManager_ApplicationRequested;
        NavigationManager.SettingsRequested += NavigationManager_SettingsRequested;

        _isLoading = false;
    }

    /// <summary>
    ///     Screenshot mode (<c>--screenshot</c>): fixed window size (device-independent pixels, e.g. 1280 x 800 is
    ///     1920 x 1200 pixels with 150 % display scaling), centered on the screen, not resizable and not maximizable.
    ///     The saved window position is neither loaded nor overwritten. The window always shows the glow of an active
    ///     window, so a screenshot tool that takes the focus doesn't change the look.
    /// </summary>
    private void ConfigureScreenshotMode()
    {
        // 16:10, readable when scaled to the width of the documentation
        const int screenshotWidth = 1280;
        const int screenshotHeight = 800;

        SaveWindowPosition = false;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        WindowState = WindowState.Normal;

        Width = MinWidth = MaxWidth = screenshotWidth;
        Height = MinHeight = MaxHeight = screenshotHeight;

        SetResourceReference(BackgroundProperty, AppearanceManager.SurfaceWindowBrushKey);
        SetResourceReference(NonActiveWindowTitleBrushProperty, AppearanceManager.SurfaceWindowBrushKey);

        Log.Info($"Screenshot mode: {Width} x {Height}");
    }

    private void MetroMainWindow_ContentRendered(object sender, EventArgs e)
    {
        WelcomeThenLoadAsync();
    }

    private async void WelcomeThenLoadAsync()
    {
        if (ConfigurationManager.Current.ShowSettingsResetNoteOnStartup)
            await DialogHelper.ShowMessageAsync(Application.Current.MainWindow, Strings.SettingsHaveBeenReset,
                Strings.SettingsFileFoundWasCorruptOrNotCompatibleMessage, ChildWindowIcon.Error);

        Load();
    }

    private void Load()
    {
        // Load application list, filter, sort, etc.
        LoadApplicationList();

        // Load the profiles
        LoadProfiles();

        // Init notify icon
        if (SettingsManager.Current.TrayIcon_AlwaysShowIcon)
            InitNotifyIcon();

        // Hide to tray after the window shows up... not nice, but otherwise the hotkeys do not work
        if (CommandLineManager.Current.Autostart && SettingsManager.Current.Autostart_StartMinimizedInTray)
            HideWindowToTray();

    }

    private async void MetroWindowMain_Closing(object sender, CancelEventArgs e)
    {
        if (!_isClosing)
        {
            // Hide the application to tray
            if (SettingsManager.Current.Window_MinimizeInsteadOfTerminating && WindowState != WindowState.Minimized)
            {
                e.Cancel = true;

                WindowState = WindowState.Minimized;

                return;
            }

            // Confirm close
            if (SettingsManager.Current.Window_ConfirmClose)
            {
                e.Cancel = true;

                // If the window is minimized, bring it to front
                if (WindowState == WindowState.Minimized)
                    BringWindowToFront();

                ConfigurationManager.OnDialogOpen();

                var result = await DialogHelper.ShowConfirmationMessageAsync(Application.Current.MainWindow, Strings.ConfirmClose,
                    Strings.ConfirmCloseMessage, ChildWindowIcon.Question, Strings.Close, Strings.Cancel);

                ConfigurationManager.OnDialogClose();

                if (!result)
                    return;

                _isClosing = true;
                Close();

                return;
            }
        }

        // Unregister HotKeys
        if (_registeredHotKeys.Count > 0)
            UnregisterHotKeys();

        // Dispose the notify icon to prevent errors
        _notifyIcon?.Dispose();
    }

    #endregion

    #region Application

    private void LoadApplicationList()
    {
        _isApplicationViewLoading = true;
        SettingsManager.Current.General_ApplicationList = [.. ApplicationManager.GetDefaultList()];
        Applications = CollectionViewSource.GetDefaultView(SettingsManager.Current.General_ApplicationList);
        _isApplicationViewLoading = false;
        SelectedApplication = Applications.Cast<ApplicationInfo>().Single();
        ApplicationViewIsExpanded = false;
    }

    private RemoteDesktopHostView _remoteDesktopHostView;

    /// <summary>
    ///     Method when the application view becomes visible (again). Either when switching the applications
    ///     or after opening and closing the settings.
    /// </summary>
    /// <param name="name">Name of the application</param>
    private void OnApplicationViewVisible(ApplicationName name)
    {
        if (name != ApplicationName.RemoteDesktop)
            return;

        if (_remoteDesktopHostView == null)
            _remoteDesktopHostView = new RemoteDesktopHostView();
        else
            _remoteDesktopHostView.OnViewVisible();

        ContentControlApplication.Content = _remoteDesktopHostView;
    }

    private void OnApplicationViewHide(ApplicationName name)
    {
        if (name == ApplicationName.RemoteDesktop)
            _remoteDesktopHostView?.OnViewHide();
    }

    private void ClearSearchOnApplicationListMinimize()
    {
        if (ApplicationViewIsExpanded)
            return;

        if (ApplicationViewIsOpen && TextBoxApplicationSearchIsFocused)
            return;

        if (ApplicationViewIsOpen && ApplicationViewIsMouseOver)
            return;

        ApplicationSearch = string.Empty;

        // Scroll into view. The selection doesn't change here, so ListViewApplication_OnSelectionChanged doesn't scroll.
        ListViewApplication.ScrollIntoView(SelectedApplication);
    }

    /// <summary>
    ///     Scrolls the selected application into view, also if it was selected from somewhere else (e.g. the dashboard,
    ///     another application or the run command).
    /// </summary>
    private void ListViewApplication_OnSelectionChanged(object sender,
        System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (ListViewApplication.SelectedItem != null)
            ListViewApplication.ScrollIntoView(ListViewApplication.SelectedItem);
    }

    private async void NavigationManager_ApplicationRequested(object sender, ApplicationRequest request)
    {
        // Requested from another window (e.g. the status window): show the main window, also for the error message below
        ShowWindow();

        // Clear the search, otherwise the application may be filtered out
        ApplicationSearch = string.Empty;

        // Try to find the application (hidden applications can't be opened)
        var application = Applications.Cast<ApplicationInfo>().FirstOrDefault(x => x.Name == request.Application);

        // Show error message if the application was not found
        if (application == null)
        {
            await DialogHelper.ShowMessageAsync(Application.Current.MainWindow, Strings.Error,
                string.Format(Strings.CouldNotFindApplicationXXXMessage,
                $"{request.Application}"), ChildWindowIcon.Error);

            return;
        }

        if (SettingsViewIsOpen)
            CloseSettings();

        // Change application view
        SelectedApplication = application;

        // Only open the application, unless the request shows a part of it (e.g. the port lookup)
        if (string.IsNullOrEmpty(request.Target) && request.Profile == null)
            return;

        // Create a new tab / perform the action in the application (only if it is shown)
        if (SelectedApplication?.Name == request.Application &&
            ContentControlApplication.Content is IApplicationRequestHandler handler)
            handler.Open(request);
        else
            Log.Warn($"Application {request.Application} cannot handle a request with a target or profile.");
    }

    /// <summary>
    ///     Disable copy, cut, paste because we cannot handle it properly in the TextBoxApplicationSearch.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void TextBoxApplicationSearch_OnPreviewExecuted(object sender, ExecutedRoutedEventArgs e)
    {
        // Disable copy, cut, paste
        if (e.Command == ApplicationCommands.Copy ||
            e.Command == ApplicationCommands.Cut ||
            e.Command == ApplicationCommands.Paste)
            e.Handled = true;
    }

    #endregion

    #region Run Command

    public ICommand OpenRunCommand => new RelayCommand(_ => OpenRunAction());

    private void OpenRunAction()
    {
        // Only one dialog at a time (e.g. the shortcut while another dialog is open)
        if (ConfigurationManager.Current.IsChildWindowOpen)
            return;

        var childWindow = new RunCommandChildWindow(this);

        // A message of an application that was run with Ctrl+Enter (the dialog stays open, e.g. an error of the Ping
        // Monitor) closes the dialog first, so the dialogs are not shown on top of each other.
        void DialogHelper_DialogOpening(object sender, EventArgs e) => CloseDialog();

        void CloseDialog()
        {
            DialogHelper.DialogOpening -= DialogHelper_DialogOpening;

            childWindow.IsOpen = false;
            ConfigurationManager.Current.IsChildWindowOpen = false;

            ConfigurationManager.OnDialogClose();
        }

        DialogHelper.DialogOpening += DialogHelper_DialogOpening;

        var childWindowViewModel = new RunCommandViewModel(instance =>
        {
            // Ctrl+Enter: the dialog stays open to run another command.
            if (!instance.KeepOpen)
                CloseDialog();

            if (instance.IsSettings)
                NavigationManager.OpenSettings();
            else
                NavigationManager.Open(instance.Request);
        }, _ => CloseDialog());

        childWindow.DataContext = childWindowViewModel;

        ConfigurationManager.Current.IsChildWindowOpen = true;

        ConfigurationManager.OnDialogOpen();

        _ = this.ShowChildWindowAsync(childWindow);
    }

    #endregion

    #region Settings

    private void OpenSettings()
    {
        OnApplicationViewHide(SelectedApplication.Name);

        if (_settingsView == null)
        {
            _settingsView = new SettingsView();
            ContentControlSettings.Content = _settingsView;
        }
        else
        {
            _settingsView.OnViewVisible();
        }

        _settingsView.ChangeSettingsView(SelectedApplication.Name);

        // Show the view (this will hide other content)
        SettingsViewIsOpen = true;
    }

    private void NavigationManager_SettingsRequested(object sender, EventArgs e)
    {
        // The settings are already open (e.g. run command "settings"), keep the current page.
        if (SettingsViewIsOpen)
            return;

        // Clear the search, otherwise no application may be selected (the settings page depends on it)
        ApplicationSearch = string.Empty;

        OpenSettings();
    }

    private void CloseSettings()
    {
        SettingsViewIsOpen = false;

        _settingsView.OnViewHide();

        // Change HotKeys
        if (SettingsManager.HotKeysChanged)
        {
            UnregisterHotKeys();
            RegisterHotKeys();

            SettingsManager.HotKeysChanged = false;
        }

        // Refresh the application view
        OnApplicationViewVisible(SelectedApplication.Name);
    }

    #endregion

    #region Profiles

    private void LoadProfiles()
    {
        _isProfileFilesLoading = true;
        ProfileFiles = new CollectionViewSource { Source = ProfileManager.ProfileFiles }.View;
        ProfileFiles.SortDescriptions.Add(
            new SortDescription(nameof(ProfileFileInfo.Name), ListSortDirection.Ascending));
        _isProfileFilesLoading = false;

        ProfileManager.OnLoadedProfileFileChangedEvent += ProfileManager_OnLoadedProfileFileChangedEvent;
        ProfileManager.OnProfileMigrationStarted += ProfileManager_OnProfileMigrationStarted;
        ProfileManager.OnProfileMigrationCompleted += ProfileManager_OnProfileMigrationCompleted;

        SelectedProfileFile = ProfileFiles.SourceCollection.Cast<ProfileFileInfo>()
            .FirstOrDefault(x => x.Name == SettingsManager.Current.Profiles_LastSelected);
        SelectedProfileFile ??= ProfileFiles.SourceCollection.Cast<ProfileFileInfo>().FirstOrDefault();
    }

    private async void LoadProfile(ProfileFileInfo info, bool showWrongPassword = false)
    {
        // Disable profile management while switching profiles
        ConfigurationManager.Current.ProfileManagerIsEnabled = false;
        ConfigurationManager.Current.ProfileManagerErrorMessage = string.Empty;

        if (info.IsEncrypted && !info.IsPasswordValid)
        {
            var childWindow = new CredentialsPasswordProfileFileChildWindow();

            var viewModel = new CredentialsPasswordProfileFileViewModel(instance =>
            {
                childWindow.IsOpen = false;

                ConfigurationManager.Current.IsChildWindowOpen = false;

                ConfigurationManager.OnDialogClose();

                info.Password = instance.Password;

                SwitchProfile(info);
            }, _ =>
            {
                childWindow.IsOpen = false;

                ConfigurationManager.Current.IsChildWindowOpen = false;

                ConfigurationManager.OnDialogClose();

                ProfileManager.Unload();
            }, info.Name, showWrongPassword);

            childWindow.Title = Strings.UnlockProfileFile;

            childWindow.DataContext = viewModel;

            ConfigurationManager.OnDialogOpen();

            ConfigurationManager.Current.IsChildWindowOpen = true;

            await this.ShowChildWindowAsync(childWindow);
        }
        else
        {
            SwitchProfile(info);
        }
    }

    private async void SwitchProfile(ProfileFileInfo info)
    {
        try
        {
            ProfileManager.Switch(info);

            // Enable profile management after successfully loading the profiles
            ConfigurationManager.Current.ProfileManagerShowUnlock = false;
            ConfigurationManager.Current.ProfileManagerIsEnabled = true;

            OnProfilesLoaded(SelectedApplication.Name);
        }
        catch (CryptographicException)
        {
            // Wrong password, try again...
            LoadProfile(info, true);
        }
        catch (Exception ex)
        {
            ConfigurationManager.Current.ProfileManagerErrorMessage =
                Strings.ProfileFileCouldNotBeLoaded;

            ConfigurationManager.OnDialogOpen();

            await DialogHelper.ShowMessageAsync(Application.Current.MainWindow, Strings.ProfileFileCouldNotBeLoaded,
                   string.Format(Strings.ProfileFileCouldNotBeLoadedMessage, ex.Message), ChildWindowIcon.Error);

            ConfigurationManager.OnDialogClose();
        }
    }

    /// <summary>
    ///   Called after profiles are loaded (e.g. to load dynamic profiles once the profile file is decrypted).
    /// </summary>
    /// <param name="name">Name of the currently selected application, used to perform application-specific actions after loading.</param>
    private void OnProfilesLoaded(ApplicationName name)
    {
        /*
        switch (name)
        {
            case ApplicationName.XXX:
                // Do stuff...
                break;
        }
        */
    }

    /// <summary>
    ///     Update the view when the loaded profile file changed
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void ProfileManager_OnLoadedProfileFileChangedEvent(object sender, ProfileFileInfoArgs e)
    {
        _isProfileFileUpdating = e.ProfileFileUpdating;

        SelectedProfileFile = ProfileFiles.SourceCollection.Cast<ProfileFileInfo>()
            .FirstOrDefault(x => x.Equals(e.ProfileFileInfo));

        _isProfileFileUpdating = false;
    }

    private void ProfileManager_OnProfileMigrationCompleted(object sender, EventArgs e)
    {
        _isProfileFileUpdating = false;
    }

    private void ProfileManager_OnProfileMigrationStarted(object sender, EventArgs e)
    {
        _isProfileFileUpdating = true;
    }

    #endregion

    #region Handle WndProc messages (Single instance, handle HotKeys, handle window size events)

    private HwndSource _hwndSource;

    private const int WmExitSizeMove = 0x232;
    private const int WmSysCommand = 0x0112;
    private const int ScMaximize = 0xF030;
    private const int ScRestore = 0xF120;

    // This is called after MainWindow() and before OnContentRendered() --> to register hotkeys...
    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);

        _hwndSource = HwndSource.FromHwnd(new WindowInteropHelper(this).Handle);
        _hwndSource?.AddHook(HwndHook);

        WindowTransparencyHelper.Apply(this, AppearanceManager.WindowTransparency);

        RegisterHotKeys();
    }

    [DebuggerStepThrough]
    private IntPtr HwndHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        // Single instance or Hotkey --> Show window
        if (msg == SingleInstance.WM_SHOWME || (msg == WmHotkey && wParam.ToInt32() == 1))
        {
            ShowWindow();
            handled = true;

            return IntPtr.Zero;
        }

        // Hotkey --> Show window and open the run command
        if (msg == WmHotkey && wParam.ToInt32() == 2)
        {
            ShowWindow();
            OpenRunAction();
            handled = true;

            return IntPtr.Zero;
        }

        // Window size events
        switch (msg)
        {
            // Handle window resize and move events
            case WmExitSizeMove:
                UpdateOnWindowResize();
                break;

            // Handle system commands (like maximize and restore)
            case WmSysCommand:

                switch (wParam.ToInt32())
                {
                    // Window is maximized
                    case ScMaximize:
                    // Window is restored (back to normal size from maximized state)
                    case ScRestore:
                        UpdateOnWindowResize();
                        break;
                }

                break;
        }

        handled = false;

        return IntPtr.Zero;
    }

    private void UpdateOnWindowResize()
    {
        foreach (var item in DragablzTabItem.GetTabItems(this))
        {
            if (item.View is RemoteDesktopControl control)
                control.UpdateOnWindowResize();
        }
    }

    #endregion

    #region Global HotKeys

    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);

    [DllImport("user32.dll")]

    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    // WM_HOTKEY
    private const int WmHotkey = 0x0312;

    /* ID | Command
     *  ---|-------------------
     *  1  | ShowWindow()
     *  2  | ShowWindow() + OpenRunAction()
     */

    private readonly List<int> _registeredHotKeys = [];

    private void RegisterHotKeys()
    {
        if (SettingsManager.Current.HotKey_ShowWindowEnabled)
            RegisterHotKey(1, SettingsManager.Current.HotKey_ShowWindowModifier,
                SettingsManager.Current.HotKey_ShowWindowKey);

        if (SettingsManager.Current.HotKey_RunCommandEnabled)
            RegisterHotKey(2, SettingsManager.Current.HotKey_RunCommandModifier,
                SettingsManager.Current.HotKey_RunCommandKey);
    }

    /// <summary>
    ///     Registers a hotkey. It fails if the combination is already used (e.g. by the other hotkey or another
    ///     application), then it is logged and not unregistered later.
    /// </summary>
    private void RegisterHotKey(int id, int modifier, int key)
    {
        if (RegisterHotKey(new WindowInteropHelper(this).Handle, id, modifier, key))
            _registeredHotKeys.Add(id);
        else
            Log.Warn($"Hotkey {id} could not be registered, the key combination is already in use.");
    }

    private void UnregisterHotKeys()
    {
        // Unregister all registered keys
        foreach (var i in _registeredHotKeys)
            UnregisterHotKey(new WindowInteropHelper(this).Handle, i);

        // Clear list
        _registeredHotKeys.Clear();
    }

    #endregion

    #region NotifyIcon

    private void InitNotifyIcon()
    {
        _notifyIcon = new NotifyIcon();

        // Get the application icon for the tray
        using (var iconStream = Application
                   .GetResourceStream(new Uri("pack://application:,,,/RDPDesk.ico"))?.Stream)
        {
            if (iconStream != null)
                _notifyIcon.Icon = new Icon(iconStream);
        }

        _notifyIcon.Text = Title;
        _notifyIcon.Click += NotifyIcon_Click;
        _notifyIcon.MouseDown += NotifyIcon_MouseDown;
        _notifyIcon.Visible = true;
    }

    private void NotifyIcon_MouseDown(object sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Right)
            return;

        var trayMenu = (ContextMenu)FindResource("ContextMenuNotifyIcon");

        trayMenu.IsOpen = true;
    }

    private void NotifyIcon_Click(object sender, EventArgs e)
    {
        var mouse = (MouseEventArgs)e;

        if (mouse.Button != MouseButtons.Left)
            return;

        ShowWindow();
    }

    private void MetroWindowMain_StateChanged(object sender, EventArgs e)
    {
        // Keep the fixed size in screenshot mode (e.g. double-click on the title bar)
        if (CommandLineManager.Current.Screenshot && WindowState == WindowState.Maximized)
        {
            WindowState = WindowState.Normal;
            return;
        }

        if (WindowState != WindowState.Minimized)
            return;

        if (SettingsManager.Current.Window_MinimizeToTrayInsteadOfTaskbar)
            HideWindowToTray();
    }

    private void ContextMenu_Opened(object sender, RoutedEventArgs e)
    {
        if (sender is ContextMenu menu)
            menu.DataContext = this;
    }

    #endregion

    #region ICommands & Actions

    public ICommand RestartApplicationCommand => new RelayCommand(_ => RestartApplicationAction());

    private void RestartApplicationAction()
    {
        RestartApplication();
    }

    public ICommand OpenWebsiteCommand => new RelayCommand(OpenWebsiteAction);

    private static void OpenWebsiteAction(object url)
    {
        ExternalProcessStarter.OpenUrl((string)url);
    }

    public ICommand OpenApplicationListCommand => new RelayCommand(_ => OpenApplicationListAction());

    private void OpenApplicationListAction()
    {
        ApplicationViewIsOpen = true;
        TextBoxApplicationSearch.Focus();
    }

    public ICommand UnlockProfileCommand => new RelayCommand(_ => UnlockProfileAction());

    private void UnlockProfileAction()
    {
        LoadProfile(SelectedProfileFile);
    }

    public ICommand OpenSettingsCommand => new RelayCommand(_ => OpenSettingsAction());

    private void OpenSettingsAction()
    {
        OpenSettings();
    }

    public ICommand OpenSettingsFromTrayCommand => new RelayCommand(_ => OpenSettingsFromTrayAction());

    private void OpenSettingsFromTrayAction()
    {
        // Bring window to front
        ShowWindow();

        OpenSettings();
    }

    public ICommand CloseSettingsCommand => new RelayCommand(_ => CloseSettingsAction());

    private void CloseSettingsAction()
    {
        CloseSettings();
    }

    public ICommand ShowWindowCommand => new RelayCommand(_ => ShowWindowAction());

    private void ShowWindowAction()
    {
        ShowWindow();
    }

    public ICommand CloseApplicationCommand => new RelayCommand(_ => CloseApplicationAction());

    private void CloseApplicationAction()
    {
        CloseApplication();
    }

    private void CloseApplication()
    {
        _isClosing = true;

        // Make it thread safe when it's called inside a dialog
        Application.Current.Dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(Close));
    }

    public void RestartApplication(bool asAdmin = false)
    {
        ExternalProcessStarter.RunProcess(ConfigurationManager.Current.ApplicationFullName,
            $"{CommandLineManager.GetParameterWithSplitIdentifier(CommandLineManager.ParameterRestartPid)}{Environment.ProcessId} {CommandLineManager.GetParameterWithSplitIdentifier(CommandLineManager.ParameterApplication)}{SelectedApplication.Name}{GetScreenshotParameter()}",
            asAdmin);

        CloseApplication();
    }

    /// <summary>
    ///     Keeps the screenshot mode after a restart (e.g. language changed, restart as administrator).
    /// </summary>
    private static string GetScreenshotParameter()
    {
        if (!CommandLineManager.Current.Screenshot)
            return string.Empty;

        return $" {CommandLineManager.ParameterScreenshot}";
    }

    public ICommand ApplicationListMouseEnterCommand => new RelayCommand(_ => ApplicationListMouseEnterAction());

    private void ApplicationListMouseEnterAction()
    {
        ApplicationViewIsMouseOver = true;
    }

    public ICommand ApplicationListMouseLeaveCommand => new RelayCommand(_ => ApplicationListMouseLeaveAction());

    private void ApplicationListMouseLeaveAction()
    {
        // Don't minimize the list, if the user has accidentally moved the mouse while searching
        if (!TextBoxApplicationSearchIsFocused)
            ApplicationViewIsOpen = false;

        ApplicationViewIsMouseOver = false;
    }

    public ICommand TextBoxSearchGotFocusCommand => new RelayCommand(_ => TextBoxSearchGotFocusAction());

    private void TextBoxSearchGotFocusAction()
    {
        TextBoxApplicationSearchIsFocused = true;
    }

    public ICommand TextBoxSearchLostFocusCommand => new RelayCommand(_ => TextBoxSearchLostFocusAction());

    private void TextBoxSearchLostFocusAction()
    {
        if (!ApplicationViewIsMouseOver)
            ApplicationViewIsOpen = false;

        TextBoxApplicationSearchIsFocused = false;
    }

    public ICommand ClearSearchCommand => new RelayCommand(_ => ClearSearchAction());

    private void ClearSearchAction()
    {
        ApplicationSearch = string.Empty;
    }

    #endregion

    #region Methods

    private void ShowWindow()
    {
        if (_isInTray)
            ShowWindowFromTray();

        if (!IsActive)
            BringWindowToFront();
    }

    private void HideWindowToTray()
    {
        if (_notifyIcon == null)
            InitNotifyIcon();

        _isInTray = true;

        if (_notifyIcon != null)
            _notifyIcon.Visible = true;

        Hide();
    }

    private void ShowWindowFromTray()
    {
        _isInTray = false;

        Show();

        _notifyIcon.Visible = SettingsManager.Current.TrayIcon_AlwaysShowIcon;
    }

    private void BringWindowToFront()
    {
        if (WindowState == WindowState.Minimized)
            WindowState = WindowState.Normal;

        Activate();
    }

    #endregion

}
