using RDPDesk.Models;
using RDPDesk.Profiles;

namespace RDPDesk;

/// <summary>
///     Request to open the RDP workspace with an optional remote target or saved profile.
/// </summary>
/// <param name="Application">Application to open.</param>
public record ApplicationRequest(ApplicationName Application)
{
    /// <summary>
    ///     Remote host or IP address, optionally with a port. If null (and no <see cref="Profile" /> is set),
    ///     the application is only opened.
    /// </summary>
    public string Target { get; init; }

    /// <summary>
    ///     Profile to run in the application with its settings. <see cref="Target" /> is ignored if set.
    /// </summary>
    public ProfileInfo Profile { get; init; }

    /// <summary>
    ///     Starts the application with the target or profile. If false, the input is only filled in, so
    ///     the options can be adjusted before starting. Remote tools always open the connect dialog (target) or connect
    ///     (profile).
    /// </summary>
    public bool Start { get; init; } = true;
}
