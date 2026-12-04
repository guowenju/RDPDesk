using System.Collections.Generic;
using RDPDesk.Controls;
using RDPDesk.Models;

namespace RDPDesk.Profiles;

public static class GroupViewManager
{
    // List of all applications
    public static List<GroupViewInfo> List =>
    [
        // General
        new GroupViewInfo(GroupViewName.General, new LucideIcon { Kind = LucideIconKind.Box }),

        // Applications
        new GroupViewInfo(GroupViewName.RemoteDesktop, ApplicationManager.GetIcon(ApplicationName.RemoteDesktop)),
    ];
}