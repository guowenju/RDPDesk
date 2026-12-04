using System;
using System.Windows;
using System.Windows.Threading;

namespace RDPDesk.Views;

public partial class CredentialsPasswordProfileFileChildWindow
{
    public CredentialsPasswordProfileFileChildWindow()
    {
        InitializeComponent();
    }

    private void ChildWindow_OnLoaded(object sender, RoutedEventArgs e)
    {
        Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle, new Action(delegate
        {
            PasswordBoxPassword.Focus();
        }));
    }
}