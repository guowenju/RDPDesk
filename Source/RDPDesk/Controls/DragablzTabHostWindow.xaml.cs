using Dragablz;
using RDPDesk.Localization;
using RDPDesk.Localization.Resources;
using RDPDesk.Models;
using RDPDesk.Models.RemoteDesktop;
using RDPDesk.Settings;
using RDPDesk.Utilities;
using RDPDesk.Utilities.WPF;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Interop;

namespace RDPDesk.Controls;

public sealed partial class DragablzTabHostWindow : INotifyPropertyChanged
{

    public DragablzTabHostWindow(ApplicationName applicationName)
    {
        InitializeComponent();
        DataContext = this;

        ApplicationName = applicationName;

        InterTabClient = new DragablzInterTabClient(applicationName);
        InterTabPartition = applicationName.ToString();

        Title =
            $"RDPDesk {AssemblyManager.Current.Version} - {ResourceTranslator.Translate(ResourceIdentifier.ApplicationName, applicationName)}";
    }

    public event PropertyChangedEventHandler PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public IInterTabClient InterTabClient { get; }

    public ApplicationName ApplicationName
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

    public string InterTabPartition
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

    public bool HeaderContextMenuIsOpen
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

    public ItemActionCallback CloseItemCommand => CloseItemAction;

    private void CloseItemAction(ItemActionCallbackArgs<TabablzControl> args)
    {
        ((IDragablzTabItem)((DragablzTabItem)args.DragablzItem.Content).View).CloseTab();
    }

    private bool RemoteDesktop_IsConnected_CanExecute(object view)
    {
        if (view is RemoteDesktopControl control)
            return control.IsConnected;

        return false;
    }

    private bool RemoteDesktop_IsDisconnected_CanExecute(object view)
    {
        if (view is RemoteDesktopControl control)
            return !control.IsConnected && !control.IsConnecting;

        return false;
    }

    // Used to block actions that would bypass view-only mode (e.g. fullscreen, Ctrl+Alt+Del).
    private bool RemoteDesktop_IsConnectedAndNotViewOnly_CanExecute(object view)
    {
        if (view is RemoteDesktopControl control)
            return control.IsConnected && !control.IsViewOnly;

        return false;
    }

    public ICommand RemoteDesktop_DisconnectCommand =>
        new RelayCommand(RemoteDesktop_DisconnectAction, RemoteDesktop_IsConnected_CanExecute);

    private void RemoteDesktop_DisconnectAction(object view)
    {
        if (view is RemoteDesktopControl control)
            if (control.DisconnectCommand.CanExecute(null))
                control.DisconnectCommand.Execute(null);
    }

    public ICommand RemoteDesktop_ReconnectCommand =>
        new RelayCommand(RemoteDesktop_ReconnectAction, RemoteDesktop_IsDisconnected_CanExecute);

    private void RemoteDesktop_ReconnectAction(object view)
    {
        if (view is RemoteDesktopControl control)
            if (control.ReconnectCommand.CanExecute(null))
                control.ReconnectCommand.Execute(null);
    }

    public ICommand RemoteDesktop_FullscreenCommand =>
        new RelayCommand(RemoteDesktop_FullscreenAction, RemoteDesktop_IsConnectedAndNotViewOnly_CanExecute);

    private void RemoteDesktop_FullscreenAction(object view)
    {
        if (view is RemoteDesktopControl control)
            control.FullScreen();
    }

    public ICommand RemoteDesktop_ViewOnlyCommand =>
        new RelayCommand(RemoteDesktop_ViewOnlyAction, RemoteDesktop_IsConnected_CanExecute);

    private void RemoteDesktop_ViewOnlyAction(object view)
    {
        if (view is RemoteDesktopControl control)
            control.ToggleViewOnly();
    }

    public ICommand RemoteDesktop_AdjustScreenCommand =>
        new RelayCommand(RemoteDesktop_AdjustScreenAction, RemoteDesktop_IsConnected_CanExecute);

    private void RemoteDesktop_AdjustScreenAction(object view)
    {
        if (view is RemoteDesktopControl control)
            _ = control.AdjustScreenAsync(force: true);
    }

    public ICommand RemoteDesktop_SendCtrlAltDelCommand =>
        new RelayCommand(view => RemoteDesktop_SendKeyAction(view, Keystroke.CtrlAltDel), RemoteDesktop_IsConnectedAndNotViewOnly_CanExecute);

    public ICommand RemoteDesktop_SendTaskManagerCommand =>
        new RelayCommand(view => RemoteDesktop_SendKeyAction(view, Keystroke.TaskManager), RemoteDesktop_IsConnectedAndNotViewOnly_CanExecute);

    public ICommand RemoteDesktop_SendLockCommand =>
        new RelayCommand(view => RemoteDesktop_SendKeyAction(view, Keystroke.Lock), RemoteDesktop_IsConnectedAndNotViewOnly_CanExecute);

    public ICommand RemoteDesktop_SendShowDesktopCommand =>
        new RelayCommand(view => RemoteDesktop_SendKeyAction(view, Keystroke.ShowDesktop), RemoteDesktop_IsConnectedAndNotViewOnly_CanExecute);

    public ICommand RemoteDesktop_SendExplorerCommand =>
        new RelayCommand(view => RemoteDesktop_SendKeyAction(view, Keystroke.Explorer), RemoteDesktop_IsConnectedAndNotViewOnly_CanExecute);

    public ICommand RemoteDesktop_SendRunDialogCommand =>
        new RelayCommand(view => RemoteDesktop_SendKeyAction(view, Keystroke.RunDialog), RemoteDesktop_IsConnectedAndNotViewOnly_CanExecute);

    private void RemoteDesktop_SendKeyAction(object view, Keystroke keystroke)
    {
        if (view is not RemoteDesktopControl control)
            return;

        try
        {
            control.SendKey(keystroke);
        }
        catch (Exception ex)
        {
            //ConfigurationManager.OnDialogOpen();

            // Use built-in message box because we have visual issues in the dragablz window
            System.Windows.MessageBox.Show($"{Strings.CouldNotSendKeystroke}\n\nMessage:\n{ex.Message}", Strings.Error, MessageBoxButton.OK, MessageBoxImage.Error);

            //ConfigurationManager.OnDialogClose();
        }
    }

    private void DragablzTabHostWindow_OnClosing(object sender, CancelEventArgs e)
    {
        foreach (var tabItem in DragablzTabItem.GetTabItems(this).ToList())
            ((IDragablzTabItem)tabItem.View).CloseTab();

        // Reset the dragging state - only if this window is dragged (e.g. closed while merged into another window,
        // IsDraggingWindowChanged doesn't change back then). Another window of the application can be dragged while
        // this one closes (e.g. its last session ended): its placeholders must stay.
        if (!VisualTreeHelper.FindVisualChildren<TabablzControl>(this).Any(x => x.IsDraggingWindow))
            return;

        switch (ApplicationName)
        {
            case ApplicationName.RemoteDesktop:
                ConfigurationManager.Current.IsRemoteDesktopWindowDragging = false;
                break;
        }
    }

    private void TabablzControl_OnIsDraggingWindowChanged(object sender, RoutedPropertyChangedEventArgs<bool> e)
    {
        // Set the dragging state
        switch (ApplicationName)
        {
            case ApplicationName.RemoteDesktop:
                ConfigurationManager.Current.IsRemoteDesktopWindowDragging = e.NewValue;
                break;
        }
    }

    private HwndSource _hwndSource;

    private const int WmExitSizeMove = 0x232;
    private const int WmSysCommand = 0x0112;
    private const int ScMaximize = 0xF030;
    private const int ScRestore = 0xF120;

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);

        _hwndSource = HwndSource.FromHwnd(new WindowInteropHelper(this).Handle);
        _hwndSource?.AddHook(HwndHook);

        WindowTransparencyHelper.Apply(this, AppearanceManager.WindowTransparency);
    }

    [DebuggerStepThrough]
    private IntPtr HwndHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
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

}
