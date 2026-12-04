using System;

namespace RDPDesk.Settings;

/// <summary>
///     Class contains information about the current executing assembly.
/// </summary>
public class AssemblyInfo
{
    /// <summary>
    ///     Creates a new instance of the <see cref="AssemblyInfo" /> class.
    /// </summary>
    public AssemblyInfo()
    {
    }

    /// <summary>
    ///     Version of the current executing assembly.
    ///     Like "2022.12.24.0".
    /// </summary>
    public Version Version { get; set; }

    /// <summary>
    ///     Installation directory containing the native application executable.
    ///     Like "C:\Program Files\RDPDesk" (also when assemblies are under lib).
    /// </summary>
    public string Location { get; set; }

    /// <summary>
    ///     Name of the current executing assembly.
    ///     Like "RDPDesk".
    /// </summary>
    public string Name { get; set; }
}
