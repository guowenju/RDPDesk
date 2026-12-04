using RDPDesk.Utilities;
using Xunit;

namespace RDPDesk.Tests.Utilities;

public class HostnameHelperTests
{

    [Theory]
    [InlineData("gateway.", "gateway")]
    [InlineData("server.example.com.", "server.example.com")]
    [InlineData("gateway", "gateway")]
    [InlineData(".", "")]
    [InlineData("", "")]
    [InlineData(null, null)]
    public void SanitizesHostname(string hostname, string expected)
    {
        Assert.Equal(expected, HostnameHelper.SanitizeHostname(hostname));
    }
}
