namespace RDPDesk.Utilities;

/// <summary>Hostname normalization shared by RDP targets and profile input.</summary>
public static class HostnameHelper
{

    public static string SanitizeHostname(string hostname) => hostname?.TrimEnd('.');
}
