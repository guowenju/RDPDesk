using System.Collections.Generic;
using RDPDesk.Controls;
using RDPDesk.Models;

namespace RDPDesk.Profiles;

/// <summary>
/// Provides centralized access to all available profile views within the application.
/// </summary>
/// <remarks>The ProfileViewManager class exposes a static list of ProfileViewInfo objects, each representing a
/// distinct application or tool, such as network utilities and monitoring features. This enables developers to
/// enumerate and display profile views, each associated with an icon and a profile group, for use in user interfaces or
/// configuration scenarios.</remarks>
public static class ProfileViewManager
{
    /// <summary>
    /// Gets a static collection of predefined profile view information, organized by general and application profiles.
    /// </summary>
    /// <remarks>The collection contains instances of ProfileViewInfo representing various network and
    /// application tools, each associated with an icon and a profile group. Use this property to access commonly used
    /// profiles for display or selection purposes.</remarks>
    public static List<ProfileViewInfo> List =>
    [
        // General
        new(ProfileName.General, new LucideIcon { Kind = LucideIconKind.Box },
            ProfileGroup.General),

        // Applications
        new(ProfileName.RemoteDesktop, ApplicationManager.GetIcon(ApplicationName.RemoteDesktop),
            ProfileGroup.Application),
    ];
}