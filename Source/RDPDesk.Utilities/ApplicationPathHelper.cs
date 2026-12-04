using System;
using System.IO;

namespace RDPDesk.Utilities;

/// <summary>Locates user-facing files beside the apphost in flat builds and lib-based releases.</summary>
public static class ApplicationPathHelper
{
    public static string GetApplicationDirectory(string entryAssemblyLocation)
    {
        var directory = Path.GetDirectoryName(Path.GetFullPath(entryAssemblyLocation));
        // A user can also name the installation folder itself "lib". In a flat
        // build its own apphost is beside the assembly, so it remains the root.
        var localAppHost = Path.Combine(directory, Path.GetFileNameWithoutExtension(entryAssemblyLocation) + ".exe");
        return string.Equals(Path.GetFileName(directory), "lib", StringComparison.OrdinalIgnoreCase) &&
               !File.Exists(localAppHost)
            ? Directory.GetParent(directory).FullName
            : directory;
    }
}
