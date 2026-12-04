using System.Text.Json;
using RDPDesk.Models.RemoteDesktop;
using RDPDesk.Profiles;
using RDPDesk.Settings;
using Xunit;
using RdpProfile = RDPDesk.Profiles.Application.RemoteDesktop;

namespace RDPDesk.Tests.Profiles;

public class RemoteDesktopProfileTests
{
    [Fact]
    public void UnsetOverridesKeepGlobalDefaults()
    {
        var defaults = new RemoteDesktopSessionInfo { Port = 3390, EnableCredSspSupport = true };
        var profile = new ProfileInfo { Host = "server.example", RemoteDesktop_Host = "server.example", RemoteDesktop_InheritHost = true };

        var result = RdpProfile.ApplyProfile(defaults, new GroupInfo(), profile);

        Assert.Equal(3390, result.Port);
        Assert.True(result.EnableCredSspSupport);
        Assert.Equal("server.example", result.Hostname);
    }

    [Fact]
    public void GroupOverridesGlobalDefaults()
    {
        var group = new GroupInfo
        {
            RemoteDesktop_OverridePort = true,
            RemoteDesktop_Port = 3391,
            RemoteDesktop_OverrideCredSspSupport = true,
            RemoteDesktop_EnableCredSspSupport = false
        };

        var result = RdpProfile.ApplyProfile(
            new RemoteDesktopSessionInfo { Port = 3389, EnableCredSspSupport = true }, group, new ProfileInfo());

        Assert.Equal(3391, result.Port);
        Assert.False(result.EnableCredSspSupport);
    }

    [Fact]
    public void ExplicitHostValuesOverrideGroupIncludingFalse()
    {
        var group = new GroupInfo
        {
            RemoteDesktop_OverridePort = true,
            RemoteDesktop_Port = 3391,
            RemoteDesktop_OverrideCredSspSupport = true,
            RemoteDesktop_EnableCredSspSupport = true
        };
        var profile = new ProfileInfo
        {
            RemoteDesktop_OverridePort = true,
            RemoteDesktop_Port = 3392,
            RemoteDesktop_OverrideCredSspSupport = true,
            RemoteDesktop_EnableCredSspSupport = false
        };

        var result = RdpProfile.ApplyProfile(new RemoteDesktopSessionInfo(), group, profile);

        Assert.Equal(3392, result.Port);
        Assert.False(result.EnableCredSspSupport);
    }

    [Fact]
    public void LegacyToolFieldsAreIgnoredWhileRdpAndCommonValuesSurvive()
    {
        const string json = """
            { "Name": "Office", "Host": "192.0.2.10", "RemoteDesktop_Host": "192.0.2.10", "RemoteDesktop_InheritHost": true,
              "RemoteDesktop_Enabled": true, "RemoteDesktop_OverridePort": true, "RemoteDesktop_Port": 3390,
              "SNMP_Version": "an obsolete value", "PowerShell_ExecutionPolicy": "obsolete" }
            """;

        var profile = JsonSerializer.Deserialize<ProfileInfo>(json);

        Assert.NotNull(profile);
        Assert.Equal("Office", profile.Name);
        Assert.Equal("192.0.2.10", profile.RemoteDesktop_Host);
        Assert.True(profile.RemoteDesktop_Enabled);
        Assert.True(profile.RemoteDesktop_OverridePort);
        Assert.Equal(3390, new ProfileInfo(profile).RemoteDesktop_Port);
        var serialized = JsonSerializer.Serialize(profile);
        Assert.DoesNotContain("SNMP_", serialized);
        Assert.DoesNotContain("PowerShell_", serialized);
    }

    [Fact]
    public void SettingsIgnoreRetiredToolsAndKeepRdpSecurityValues()
    {
        const string json = """
            { "RemoteDesktop_Port": 3390, "RemoteDesktop_EnableCredSspSupport": true,
              "RemoteDesktop_AuthenticationLevel": 2, "SNMP_Version": "obsolete",
              "PowerShell_ExecutionPolicy": "obsolete", "Dashboard_LatencyTargets": [] }
            """;

        var settings = JsonSerializer.Deserialize<SettingsInfo>(json);

        Assert.NotNull(settings);
        Assert.Equal(3390, settings.RemoteDesktop_Port);
        Assert.True(settings.RemoteDesktop_EnableCredSspSupport);
        Assert.Equal((uint)2, settings.RemoteDesktop_AuthenticationLevel);
    }
}
