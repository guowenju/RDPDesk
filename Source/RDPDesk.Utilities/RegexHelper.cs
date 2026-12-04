using System.Text.RegularExpressions;

namespace RDPDesk.Utilities;

public static partial class RegexHelper
{
    /// <summary>
    /// Represents a regular expression pattern that matches valid IPv4 address values.
    /// </summary>
    private const string IPv4AddressValues =
        @"((25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)";

    /// <summary>
    /// Represents a regular expression pattern that matches a label of a hostname (1-63 characters, letters, digits and
    /// hyphens, not starting or ending with a hyphen).
    /// </summary>
    private const string HostnameLabelValues = @"[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?";

    /// <summary>
    /// Represents a regular expression pattern that matches valid hostnames or fully qualified domain names (FQDNs).
    /// Every label follows <see cref="HostnameLabelValues" />. The last label (or the hostname) must contain a letter,
    /// so IPv4 addresses, shortened or partly typed ones (e.g. "10.0.0.", "192.168.1") are not hostnames.
    /// </summary>
    private const string HostnameOrDomainValues =
        $@"(?=.{{1,255}}$)(?:{HostnameLabelValues}\.)*(?=[A-Za-z0-9-]*[A-Za-z]){HostnameLabelValues}\.?";

    /// <summary>
    /// Provides a compiled regular expression that matches valid IPv4 addresses in dot-decimal notation like "192.168.178.0".
    /// </summary>
    /// <returns>A <see cref="Regex"/> instance that matches IPv4 addresses in the format "x.x.x.x", where each x is a number
    /// from 0 to 255.</returns>
    [GeneratedRegex($"^{IPv4AddressValues}$")]
    public static partial Regex IPv4AddressRegex();

    /// <summary>
    /// Provides a compiled regular expression that matches valid hostnames or fully qualified domain names (FQDNs) like
    /// server-01 or server-01.example.com.
    /// </summary>
    /// <returns> A <see cref="Regex"/> instance that matches valid hostnames or FQDNs.</returns>
    [GeneratedRegex($@"^{HostnameOrDomainValues}$")]
    public static partial Regex HostnameOrDomainRegex();

    /// <summary>
    /// Creates a regular expression that matches a local directory path or one using environment variables,
    /// like "C:\Temp", "C:\My Settings", "%AppData%\settings".
    /// </summary>
    /// <returns>A <see cref="Regex"/> instance that matches valid local directory paths.</returns>
    [GeneratedRegex($@"^(?:%[^%]+%|[a-zA-Z]\:)(\\[a-zA-Z0-9_\-\s\.]+)+\\?$")]
    public static partial Regex DirectoryPathWithEnvironmentVariablesRegex();

    /// <summary>
    /// Creates a regular expression that matches a UNC path like "\\server\share", "\\server\c$\settings".
    /// The share name may end with $ for hidden shares.
    /// </summary>
    /// <returns>A <see cref="Regex"/> instance that matches valid UNC paths.</returns>
    [GeneratedRegex($@"^\\\\[a-zA-Z0-9_\-\.]+(\\[a-zA-Z0-9_\-\s\.]+\$?)(\\[a-zA-Z0-9_\-\s\.]+)*\\?$")]
    public static partial Regex UncPathRegex();

    // Match IPv6 address like ::1
    // ReSharper disable once InconsistentNaming
    public const string IPv6AddressRegex =
        @"(?:^|(?<=\s))(([0-9a-fA-F]{1,4}:){7,7}[0-9a-fA-F]{1,4}|([0-9a-fA-F]{1,4}:){1,7}:|([0-9a-fA-F]{1,4}:){1,6}:[0-9a-fA-F]{1,4}|([0-9a-fA-F]{1,4}:){1,5}(:[0-9a-fA-F]{1,4}){1,2}|([0-9a-fA-F]{1,4}:){1,4}(:[0-9a-fA-F]{1,4}){1,3}|([0-9a-fA-F]{1,4}:){1,3}(:[0-9a-fA-F]{1,4}){1,4}|([0-9a-fA-F]{1,4}:){1,2}(:[0-9a-fA-F]{1,4}){1,5}|[0-9a-fA-F]{1,4}:((:[0-9a-fA-F]{1,4}){1,6})|:((:[0-9a-fA-F]{1,4}){1,7}|:)|fe80:(:[0-9a-fA-F]{0,4}){0,4}%[0-9a-zA-Z]{1,}|::(ffff(:0{1,4}){0,1}:){0,1}((25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9])\.){3,3}(25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9])|([0-9a-fA-F]{1,4}:){1,4}:((25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9])\.){3,3}(25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9]))(?=\s|$)";

    // Private port values (1-65535, without leading zeros)
    private const string PortValues =
        @"(6553[0-5]|655[0-2][0-9]|65[0-4][0-9]{2}|6[0-4][0-9]{3}|[1-5][0-9]{4}|[1-9][0-9]{0,3})";

    // Match a port between 1-65535
    public const string PortRegex = $@"^{PortValues}$";

    /// <summary>
    /// Provides a compiled regular expression that matches a Windows username in SAM format (DOMAIN\user or .\user),
    /// UPN format (user@domain.com), or a simple username (user).
    /// </summary>
    /// <returns>A <see cref="Regex"/> instance that matches Windows usernames.</returns>
    [GeneratedRegex(@"^([\w.-]+\\)?[\w.-]+(@[\w.-]+)?$")]
    public static partial Regex WindowsUsernameRegex();

    /// <summary>
    /// Provides a compiled regular expression that matches a valid LDAP distinguished name like "DC=example,DC=com".
    /// Each component must have the form attr=value; deep syntax is left to the directory server.
    /// </summary>
    /// <returns>A <see cref="Regex"/> instance that matches LDAP distinguished names.</returns>
    [GeneratedRegex(@"^[A-Za-z][A-Za-z0-9-]*=[^,]+(,\s*[A-Za-z][A-Za-z0-9-]*=[^,]+)*$")]
    public static partial Regex LdapSearchBaseRegex();

}
