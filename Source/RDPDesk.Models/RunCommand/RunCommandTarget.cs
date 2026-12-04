using System;
using System.Linq;
using System.Net;
using RDPDesk.Utilities;

namespace RDPDesk.Models.RunCommand;

public static class RunCommandTarget
{
    public static RunCommandTargetKind GetKind(string target)
    {
        if (string.IsNullOrWhiteSpace(target) || target.Any(char.IsWhiteSpace))
            return RunCommandTargetKind.None;
        if (InputConverter.TryGetHostFromUrl(target, out _))
            return RunCommandTargetKind.URL;
        if (target.IndexOfAny([';', '/', '!']) >= 0)
            return RunCommandTargetKind.None;
        var host = target;
        if (host.StartsWith('['))
        {
            var end = host.IndexOf(']');
            if (end < 0 || end + 1 < host.Length && (host[end + 1] != ':' || !ValidPort(host[(end + 2)..])))
                return RunCommandTargetKind.None;
            host = host[1..end];
        }
        else if (host.Count(x => x == ':') == 1)
        {
            var split = host.LastIndexOf(':');
            if (!ValidPort(host[(split + 1)..]))
                return RunCommandTargetKind.None;
            host = host[..split];
        }
        if (IPAddress.TryParse(host, out _) && (host.Count(x => x == '.') == 3 || host.Contains(':')))
            return RunCommandTargetKind.Host;
        if (!RegexHelper.HostnameOrDomainRegex().IsMatch(host))
            return RunCommandTargetKind.None;
        return host.TrimEnd('.').Contains('.') ? RunCommandTargetKind.Host : RunCommandTargetKind.Hostname;
    }

    private static bool ValidPort(string value) => int.TryParse(value, out var port) && port is > 0 and <= 65535;
}
