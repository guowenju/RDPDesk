using System.Windows;
using Dragablz;
using RDPDesk.Models;

namespace RDPDesk.Controls;

public class DragablzInterTabClient(ApplicationName applicationName) : IInterTabClient
{
    public INewTabHost<Window> GetNewHost(IInterTabClient interTabClient, object partition, TabablzControl source)
    {
        var dragablzTabHostWindow = new DragablzTabHostWindow(applicationName);
        return new NewTabHost<DragablzTabHostWindow>(dragablzTabHostWindow, dragablzTabHostWindow.TabsContainer);
    }

    public TabEmptiedResponse TabEmptiedHandler(TabablzControl tabControl, Window window)
    {
        return window is MainWindow
            ? TabEmptiedResponse.CloseLayoutBranch
            : TabEmptiedResponse.CloseWindowOrLayoutBranch;
    }
}