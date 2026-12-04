using RDPDesk.Utilities;
using Xunit;

namespace RDPDesk.Tests.Utilities;

public class InputConverterTests
{
    [Theory]
    [InlineData("https://borntoberoot.net", "borntoberoot.net")]
    [InlineData("https://borntoberoot.net/query?x=1#top", "borntoberoot.net")]
    [InlineData(" https://BornToBeRoot.net/ ", "borntoberoot.net")]
    [InlineData("http://10.0.0.1:8080/", "10.0.0.1")]
    [InlineData("https://[2001:db8::1]/", "2001:db8::1")]
    [InlineData("https://[2001:db8::1]:8443/path", "2001:db8::1")]
    [InlineData("https://user:password@server-01/", "server-01")]
    [InlineData("ssh://admin@server-01:2222", "server-01")]
    [InlineData("rdp://server-01", "server-01")]
    [InlineData("ftp://ftp.borntoberoot.net/file.txt", "ftp.borntoberoot.net")]
    [InlineData("https://bücher.de/", "xn--bcher-kva.de")]
    [InlineData("https://borntoberoot.net./docs", "borntoberoot.net")]
    public void TryGetHostFromUrl(string entry, string host)
    {
        Assert.True(InputConverter.TryGetHostFromUrl(entry, out var result));
        Assert.Equal(host, result);
    }

    [Theory]
    [InlineData("borntoberoot.net")]
    [InlineData("server-01")]
    [InlineData("10.0.0.1")]
    [InlineData("10.0.0.0/24")]
    [InlineData("borntoberoot.net/24")]
    [InlineData("2001:db8::1")]
    [InlineData("server-01:3389")]
    [InlineData("localhost:8080")]
    [InlineData("!10.0.0.1")]
    [InlineData("mailto:admin@borntoberoot.net")]
    [InlineData("file:///C:/temp/test.txt")]
    [InlineData(@"\\server-01\share")]
    [InlineData("https://")]
    [InlineData("")]
    [InlineData(null)]
    public void TryGetHostFromUrlNoUrl(string entry)
    {
        Assert.False(InputConverter.TryGetHostFromUrl(entry, out var host));
        Assert.Null(host);
    }

}
