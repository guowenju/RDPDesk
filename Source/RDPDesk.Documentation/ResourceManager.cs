using System.Collections.Generic;
using RDPDesk.Localization.Resources;

namespace RDPDesk.Documentation;

/// <summary>
///     This class provides information's about resources used within the program.
/// </summary>
public static class ResourceManager
{
    /// <summary>
    ///     Static list with all resources that are used.
    /// </summary>
    public static List<ResourceInfo> List =>
    [
        new("flag-icon-css", "https://github.com/lipis/flag-icon-css", Strings.Resource_Flag_Description)
    ];
}
