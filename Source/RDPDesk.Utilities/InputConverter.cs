using System;

namespace RDPDesk.Utilities;

public static class InputConverter
{
    /// <summary>
    ///     Gets the host of a URL. A URL contains "://" (any scheme, e.g. "https", "ssh", "rdp") and a host, so a host,
    ///     a subnet ("10.0.0.0/24"), "server:3389", a UNC path or "mailto:" are not URLs.
    /// </summary>
    /// <param name="entry">Entry of a host input (e.g. "https://borntoberoot.net/docs").</param>
    /// <param name="host">
    ///     Host of the URL: an IPv6 address without brackets and zone ID, an internationalized domain name in its ASCII
    ///     form ("xn--bcher-kva.de"), which is accepted by the validators.
    /// </param>
    /// <returns>True if the entry is a URL with a host.</returns>
    public static bool TryGetHostFromUrl(string entry, out string host)
    {
        host = null;

        var value = entry?.Trim();

        if (string.IsNullOrEmpty(value) || !value.Contains("://") ||
            !Uri.TryCreate(value, UriKind.Absolute, out var uri))
            return false;

        // IPv6 without brackets and zone ID, a hostname without the trailing dot of a fully qualified name
        var idnHost = uri.HostNameType == UriHostNameType.IPv6
            ? uri.IdnHost.Trim('[', ']').Split('%')[0]
            : uri.IdnHost.TrimEnd('.');

        if (string.IsNullOrEmpty(idnHost))
            return false;

        host = idnHost;

        return true;
    }

}
