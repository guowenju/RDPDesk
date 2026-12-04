using RDPDesk.Controls;
using RDPDesk.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;

namespace RDPDesk.Models;

/// <summary>
///     Provides methods to manage applications.
/// </summary>
public static class ApplicationManager
{
    /// <summary>
    ///     Returns the tools available in RDPDesk.
    /// </summary>
    /// <returns>IEnumerable with <see cref="ApplicationName" />.</returns>
    public static IEnumerable<ApplicationName> GetNames()
    {
        return [ApplicationName.RemoteDesktop];
    }

    /// <summary>
    ///     Method returns a default list with all <see cref="ApplicationInfo" /> and sets
    ///     the default properties for each application.
    /// </summary>
    /// <returns>IEnumerable with <see cref="ApplicationInfo" />.</returns>
    public static IEnumerable<ApplicationInfo> GetDefaultList()
    {
        return [new ApplicationInfo(ApplicationName.RemoteDesktop, true, true)];
    }

    /// <summary>Normalizes a host for the Windows RDP client.</summary>
    public static string GetHostForApplication(ApplicationName name, string host)
    {
        return name == ApplicationName.RemoteDesktop ? HostnameHelper.SanitizeHostname(host) : host;
    }

    /// <summary>
    ///     Method will return the icon based on <see cref="ApplicationName" />.
    /// </summary>
    /// <param name="name">
    ///     <see cref="ApplicationName" />
    /// </param>
    /// <returns>Application icon as <see cref="Canvas" />.</returns>
    public static Canvas GetIcon(ApplicationName name)
    {
        var canvas = new Canvas();

        switch (name)
        {
            case ApplicationName.RemoteDesktop:
                canvas.Children.Add(new LucideIcon { Kind = LucideIconKind.Monitor });
                break;
            case ApplicationName.None:
            default:
                canvas.Children.Add(new LucideIcon { Kind = LucideIconKind.Frown });
                break;
        }

        return canvas;
    }
}
