using System;
using System.Windows;
using System.Windows.Threading;

namespace RDPDesk.Views;

public partial class ProfileFileChildWindow
{
    public ProfileFileChildWindow()
    {
        InitializeComponent();
    }

    private void ChildWindow_OnLoaded(object sender, RoutedEventArgs e)
    {
        Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle, new Action(delegate
        {
            TextBoxName.Focus();
            TextBoxName.CaretIndex = TextBoxName.Text.Length;
        }));
    }
}