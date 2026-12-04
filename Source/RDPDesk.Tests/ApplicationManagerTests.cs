using System.Text.Json;
using RDPDesk.Models;
using Xunit;

namespace RDPDesk.Tests;

public class ApplicationManagerTests
{
    [Fact]
    public void OnlyRemoteDesktopIsRegistered()
    {
        Assert.Equal([ApplicationName.RemoteDesktop], ApplicationManager.GetNames());
    }

    [Fact]
    public void RemoteDesktopIsVisibleAndDefault()
    {
        var application = Assert.Single(ApplicationManager.GetDefaultList());

        Assert.Equal(ApplicationName.RemoteDesktop, application.Name);
        Assert.True(application.IsVisible);
        Assert.True(application.IsDefault);
    }

    [Fact]
    public void RdpHostnameIsNormalizedForWindows()
    {
        Assert.Equal("gateway", ApplicationManager.GetHostForApplication(ApplicationName.RemoteDesktop, "gateway."));
    }

    [Fact]
    public void HostForApplicationKeepsIPAddress()
    {
        Assert.Equal("10.0.0.1", ApplicationManager.GetHostForApplication(ApplicationName.RemoteDesktop, "10.0.0.1"));
    }

    [Theory]
    [InlineData("\"RemoteDesktop\"", ApplicationName.RemoteDesktop)]
    [InlineData("9", ApplicationName.RemoteDesktop)]
    [InlineData("\"SNMP\"", ApplicationName.None)]
    [InlineData("999", ApplicationName.None)]
    public void LegacyApplicationNamesDoNotBreakSettings(string json, ApplicationName expected) =>
        Assert.Equal(expected, JsonSerializer.Deserialize<ApplicationName>(json));
}
