using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace RDPDesk.Models.Updates;

/// <summary>Checks public releases for the selected update channel without downloading or executing application files.</summary>
public sealed class ReleaseChecker(HttpClient client)
{
    public const string ReleasesUrl = "https://github.com/guowenju/RDPDesk/releases";
    private const string ApiUrl = "https://api.github.com/repos/guowenju/RDPDesk/releases/latest";

    public async Task<ReleaseInfo> CheckAsync(CancellationToken cancellationToken = default, bool includePreReleases = false)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, includePreReleases ? ApiUrl.Replace("/latest", "?per_page=100") : ApiUrl);
        request.Headers.UserAgent.ParseAdd("RDPDesk/1.0");
        request.Headers.Accept.ParseAdd("application/vnd.github+json");
        using var response = await client.SendAsync(request, cancellationToken).ConfigureAwait(false);
        // A public repository with no published stable release returns 404.
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        if (includePreReleases)
        {
            var releases = await response.Content.ReadFromJsonAsync<ReleaseInfo[]>(cancellationToken).ConfigureAwait(false);
            return releases?.Where(x => x != null && !x.Draft && x.ParsedVersion != null)
                .OrderByDescending(x => x.ParsedVersion).ThenBy(x => x.Prerelease).FirstOrDefault();
        }
        var release = await response.Content.ReadFromJsonAsync<ReleaseInfo>(cancellationToken).ConfigureAwait(false);
        if (release == null || release.Draft || release.Prerelease || release.ParsedVersion == null)
            throw new FormatException("The latest release does not have a supported stable version tag.");

        return release;
    }
}

public sealed class ReleaseInfo
{
    [JsonPropertyName("tag_name")]
    public string Tag { get; set; }

    [JsonPropertyName("draft")]
    public bool Draft { get; set; }

    [JsonPropertyName("prerelease")]
    public bool Prerelease { get; set; }

    // Normalize missing build/revision parts so 1.2 and 1.2.0.0 compare equally.
    [JsonIgnore]
    public Version ParsedVersion => Version.TryParse(Prerelease ? Tag?.TrimStart('v', 'V').Split('-')[0] : Tag?.TrimStart('v', 'V'), out var version)
        ? new Version(version.Major, version.Minor, Math.Max(0, version.Build), Math.Max(0, version.Revision))
        : null;

    [JsonIgnore]
    public string DownloadUrl => $"{ReleaseChecker.ReleasesUrl}/tag/{Uri.EscapeDataString(Tag)}";
}
