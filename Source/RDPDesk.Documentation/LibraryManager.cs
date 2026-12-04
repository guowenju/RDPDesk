using System.Collections.Generic;
using System.IO;
using System.Reflection;
using RDPDesk.Localization.Resources;
using RDPDesk.Utilities;

namespace RDPDesk.Documentation;

/// <summary>
///     This class provides information's about libraries used within the program.
/// </summary>
public static class LibraryManager
{
    /// <summary>
    ///     Name of the license folder.
    /// </summary>
    private const string LicenseFolderName = "Licenses";

    /// <summary>
    ///     Static list with all libraries that are used.
    /// </summary>
    public static List<LibraryInfo> List =>
    [
        new("AirspaceFixer", "https://github.com/chris84948/AirspaceFixer",
            Strings.Library_AirspaceFixer_Description,
            Strings.License_MITLicense,
            "https://github.com/chris84948/AirspaceFixer/blob/master/LICENSE"),
        new("AirspaceFixerDotNet", "https://github.com/ellipticbit/AirspaceFixerDotNet",
            Strings.Library_AirspaceFixer_Description,
            Strings.License_MITLicense,
            "https://github.com/ellipticbit/AirspaceFixerDotNet/blob/master/LICENSE"),
        new("ControlzEx", "https://github.com/ControlzEx/ControlzEx",
            Strings.Library_ControlzEx_Description,
            Strings.License_MITLicense,
            "https://github.com/ControlzEx/ControlzEx/blob/develop/LICENSE"),
        new("Dragablz", "https://github.com/ButchersBoy/Dragablz",
            Strings.Library_Dragablz_Description,
            Strings.License_MITLicense,
            "https://github.com/ButchersBoy/Dragablz/blob/master/LICENSE"),
        new("GongSolutions.Wpf.DragDrop", "https://github.com/punker76/gong-wpf-dragdrop",
            Strings.Library_GongSolutionsWpfDragDrop_Description,
            Strings.License_BDS3Clause,
            "https://github.com/punker76/gong-wpf-dragdrop/blob/develop/LICENSE"),
        new("log4net", "https://logging.apache.org/log4net/",
            Strings.Library_log4net_Description,
            Strings.License_ApacheLicense2dot0,
            "https://github.com/apache/logging-log4net/blob/master/LICENSE"),
        new("Lucide", "https://lucide.dev",
            Strings.Library_Lucide_Description,
            Strings.License_ISCLicense,
            "https://github.com/lucide-icons/lucide/blob/main/LICENSE"),
        new("MahApps.Metro", "https://github.com/mahapps/mahapps.metro",
            Strings.Library_MahAppsMetro_Description,
            Strings.License_MITLicense,
            "https://github.com/MahApps/MahApps.Metro/blob/master/LICENSE"),
        new("MahApps.Metro.SimpleChildWindow", "https://github.com/punker76/MahApps.Metro.SimpleChildWindow",
            Strings.Library_MahAppsMetroSimpleChildWindow_Description,
            Strings.License_MITLicense,
            "https://github.com/punker76/MahApps.Metro.SimpleChildWindow/blob/f17d0def889df10f92f00e9f2240ace90b67f24a/LICENSE"),
        new("Microsoft.Xaml.Behaviors.Wpf", "https://github.com/microsoft/XamlBehaviorsWpf",
            Strings.Library_XamlBehaviorsWpf_Description,
            Strings.License_MITLicense,
            "https://github.com/microsoft/XamlBehaviorsWpf/blob/master/LICENSE"),
    ];


    /// <summary>
    ///     Method to get the license folder location.
    /// </summary>
    /// <returns>Location of the license folder.</returns>
    public static string GetLicenseLocation()
    {
        return Path.Combine(
            ApplicationPathHelper.GetApplicationDirectory(Assembly.GetEntryAssembly()?.Location ??
            throw new DirectoryNotFoundException(
                "Program execution directory not found, while trying to build path to license directory!")),
            LicenseFolderName);
    }
}
