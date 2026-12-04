using System;
using System.Globalization;
using RDPDesk.Localization.Resources;
using RDPDesk.Models.RemoteDesktop;
using Xunit;

namespace RDPDesk.Tests.Localization;

public class ResourceTests
{
    [Theory]
    [InlineData("ApplicationName_RemoteDesktop", "远程桌面")]
    [InlineData("SettingsName_Appearance", "外观")]
    [InlineData("SettingsName_Update", "更新")]
    [InlineData("UpdateCheck", "检查更新")]
    [InlineData("UpdateDownload", "打开下载页面")]
    [InlineData("UpdateChecking", "正在检查 GitHub 版本…")]
    public void ExistingChineseLabelsSurvivePruning(string key, string expected) =>
        Assert.Equal(expected, Strings.ResourceManager.GetString(key, new CultureInfo("zh-CN")));

    [Fact]
    public void RdpOptionTranslationsRemainAvailableForDynamicLookup()
    {
        Check<AudioCaptureRedirectionMode>("RemoteDesktopAudioCaptureRedirectionMode");
        Check<AudioRedirectionMode>("RemoteDesktopAudioRedirectionMode");
        Check<GatewayUserSelectedCredsSource>("RemoteDesktopGatewayServerLogonMethod");
        Check<KeyboardHookMode>("RemoteDesktopKeyboardHookMode");
        Check<NetworkConnectionType>("RemoteDesktopNetworkConnectionType");
    }

    private static void Check<T>(string prefix) where T : struct, Enum
    {
        foreach (var value in Enum.GetNames<T>())
            Assert.False(string.IsNullOrWhiteSpace(Strings.ResourceManager.GetString($"{prefix}_{value}", CultureInfo.InvariantCulture)), $"Missing dynamic resource: {prefix}_{value}");
    }
}
