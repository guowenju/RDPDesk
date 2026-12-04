using System.Text.Json;
using RDPDesk.Settings;
using Xunit;

namespace RDPDesk.Tests.Settings;

public class UpdateSettingsTests
{
    [Fact]
    public void StartupAndPreviewChecksAreOptInForExistingSettings()
    {
        var settings = JsonSerializer.Deserialize<SettingsInfo>("{}");
        Assert.False(settings.Update_CheckForUpdatesAtStartup);
        Assert.False(settings.Update_CheckForPreReleases);
    }

    [Fact]
    public void UpdatePreferencesPersistUsingOriginalPropertyNames()
    {
        var settings = new SettingsInfo { Update_CheckForUpdatesAtStartup = true, Update_CheckForPreReleases = true };
        Assert.True(settings.SettingsChanged);
        var copy = JsonSerializer.Deserialize<SettingsInfo>(JsonSerializer.Serialize(settings));
        Assert.True(copy.Update_CheckForUpdatesAtStartup);
        Assert.True(copy.Update_CheckForPreReleases);
        Assert.Equal(8, (int)SettingsName.Update);
        Assert.Equal(19, (int)SettingsName.RemoteDesktop);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AdministratorCanExplicitlyManageStartupCheck(bool value)
    {
        var policy = JsonSerializer.Deserialize<PolicyInfo>("{\"Update_CheckForUpdatesAtStartup\":" + value.ToString().ToLowerInvariant() + "}");
        Assert.Equal(value, policy.Update_CheckForUpdatesAtStartup);
        Assert.Null(JsonSerializer.Deserialize<PolicyInfo>("{}").Update_CheckForUpdatesAtStartup);
    }
}
