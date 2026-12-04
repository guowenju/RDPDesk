using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using RDPDesk.Utilities;
using Xunit;

namespace RDPDesk.Tests.Utilities;

public class RegexHelperTests
{

    [Theory]
    [InlineData("1", true)]
    [InlineData("3389", true)]
    [InlineData("65535", true)]
    [InlineData("", false)]
    [InlineData("0", false)]
    [InlineData("65536", false)]
    [InlineData("05555", false)]
    public void Port(string input, bool isMatch)
    {
        Assert.Equal(isMatch, Regex.IsMatch(input, RegexHelper.PortRegex));
    }

    [Theory]
    [InlineData("server-01", true)]
    [InlineData("server-01.example.com", true)]
    [InlineData("example.com.", true)]
    [InlineData("123abc", true)]
    [InlineData("-server", false)]
    [InlineData("server-", false)]
    [InlineData("server.-bad-.com", false)]
    [InlineData("a..b", false)]
    // IPv4 addresses, shortened or partly typed ones are not hostnames (checked separately)
    [InlineData("10.0.0.1", false)]
    [InlineData("10.0.0.", false)]
    [InlineData("192.168.1", false)]
    [InlineData("1234", false)]
    public void HostnameOrDomain(string input, bool isMatch)
    {
        Assert.Equal(isMatch, RegexHelper.HostnameOrDomainRegex().IsMatch(input));
    }
    [Fact]
    public void HostnameValidationHasNoCatastrophicBacktracking()
    {
        var input = "a" + string.Concat(System.Linq.Enumerable.Repeat(".a", 100)) + "!";
        var timer = System.Diagnostics.Stopwatch.StartNew();
        Assert.DoesNotMatch(RegexHelper.HostnameOrDomainRegex(), input);
        Assert.True(timer.ElapsedMilliseconds < 1000);
    }
}
