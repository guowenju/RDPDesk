using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using RDPDesk.Models.Updates;
using Xunit;

namespace RDPDesk.Tests.Models;

public class ReleaseCheckerTests
{
    [Theory]
    [InlineData("v2026.12.3.0", "2026.12.3.0")]
    [InlineData("2026.12.4.0", "2026.12.4.0")]
    [InlineData("1.2", "1.2.0.0")]
    public void ParsesStableTags(string tag, string expected) =>
        Assert.Equal(new Version(expected), new ReleaseInfo { Tag = tag }.ParsedVersion);

    [Theory]
    [InlineData("v1.2.3-beta")]
    [InlineData("unversioned")]
    [InlineData(null)]
    public void RejectsUnsupportedTags(string tag) => Assert.Null(new ReleaseInfo { Tag = tag }.ParsedVersion);

    [Fact]
    public async Task QueriesForkAndReturnsVersionedDownloadPage()
    {
        using var client = new HttpClient(new Handler(request =>
        {
            Assert.Equal("https://api.github.com/repos/guowenju/RDPDesk/releases/latest", request.RequestUri.AbsoluteUri);
            Assert.NotEmpty(request.Headers.UserAgent);
            Assert.Contains("application/vnd.github+json", request.Headers.Accept.ToString());
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{\"tag_name\":\"v2026.12.4.0\"}") };
        }));
        var release = await new ReleaseChecker(client).CheckAsync(TestContext.Current.CancellationToken);
        Assert.True(release.ParsedVersion > new Version(2026, 12, 3, 0));
        Assert.Equal("https://github.com/guowenju/RDPDesk/releases/tag/v2026.12.4.0", release.DownloadUrl);
    }

    [Theory]
    [InlineData("{\"tag_name\":\"v1.2.3.0\",\"draft\":true}")]
    [InlineData("{\"tag_name\":\"v1.2.3.0\",\"prerelease\":true}")]
    [InlineData("{\"tag_name\":\"nightly\"}")]
    public async Task RejectsDraftPrereleaseAndInvalidVersion(string json)
    {
        using var client = new HttpClient(new Handler(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json) }));
        await Assert.ThrowsAsync<FormatException>(() => new ReleaseChecker(client).CheckAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task NoPublicReleaseIsNotReportedAsCurrent()
    {
        using var client = new HttpClient(new Handler(_ => new HttpResponseMessage(HttpStatusCode.NotFound)));
        Assert.Null(await new ReleaseChecker(client).CheckAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task PreviewChannelSelectsHighestVersionAndSkipsDraftsAndInvalidTags()
    {
        using var client = new HttpClient(new Handler(request =>
        {
            Assert.Equal("https://api.github.com/repos/guowenju/RDPDesk/releases?per_page=100", request.RequestUri.AbsoluteUri);
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("""
                [{"tag_name":"v2026.12.4.0"},
                 {"tag_name":"v2026.12.9.0","draft":true},
                 {"tag_name":"nightly","prerelease":true},
                 {"tag_name":"v2026.12.5.0-beta.1","prerelease":true}]
                """) };
        }));
        var release = await new ReleaseChecker(client).CheckAsync(TestContext.Current.CancellationToken, true);
        Assert.Equal("v2026.12.5.0-beta.1", release.Tag);
        Assert.Equal(new Version(2026, 12, 5, 0), release.ParsedVersion);
        Assert.EndsWith("/tag/v2026.12.5.0-beta.1", release.DownloadUrl);
    }

    [Fact]
    public async Task StableReleaseWinsWhenPreviewHasSameBaseVersion()
    {
        using var client = new HttpClient(new Handler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("""[{"tag_name":"v1.2.3-beta","prerelease":true},{"tag_name":"v1.2.3"}]""")
        }));
        Assert.False((await new ReleaseChecker(client).CheckAsync(TestContext.Current.CancellationToken, true)).Prerelease);
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("[{\"tag_name\":\"v1.2.3\",\"draft\":true}]")]
    public async Task EmptyPreviewChannelReturnsNoRelease(string json)
    {
        using var client = new HttpClient(new Handler(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json) }));
        Assert.Null(await new ReleaseChecker(client).CheckAsync(TestContext.Current.CancellationToken, true));
    }

    [Theory]
    [InlineData(HttpStatusCode.Forbidden)]
    [InlineData(HttpStatusCode.TooManyRequests)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task ApiFailuresAreNotReportedAsCurrent(HttpStatusCode status)
    {
        using var client = new HttpClient(new Handler(_ => new HttpResponseMessage(status)));
        await Assert.ThrowsAsync<HttpRequestException>(() => new ReleaseChecker(client).CheckAsync(TestContext.Current.CancellationToken));
    }

    private sealed class Handler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(respond(request));
    }
}
