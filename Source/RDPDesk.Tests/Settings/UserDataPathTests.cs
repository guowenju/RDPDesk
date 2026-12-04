using System;
using System.IO;
using RDPDesk.Profiles;
using RDPDesk.Settings;
using Xunit;

namespace RDPDesk.Tests.Settings;

public class UserDataPathTests
{
    [Fact]
    public void NonPortableDefaultsUseVustUnderCurrentUserProfile()
    {
        var root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".vust", AssemblyManager.Current.Name);

        Assert.Equal(Path.Combine(root, "Settings"), SettingsManager.GetDefaultSettingsFolderLocation());
        Assert.Equal(Path.Combine(root, "Profiles"), ProfileManager.GetDefaultProfilesFolderLocation());
    }

    [Fact]
    public void PortablePathsRemainBesideExecutable()
    {
        var root = Path.Combine(AssemblyManager.Current.Location, AssemblyManager.Current.Name);

        Assert.Equal(Path.Combine(root, "Settings"), SettingsManager.GetPortableSettingsFolderLocation());
        Assert.Equal(Path.Combine(root, "Profiles"), ProfileManager.GetPortableProfilesFolderLocation());
        Assert.NotEqual(SettingsManager.GetDefaultSettingsFolderLocation(), SettingsManager.GetPortableSettingsFolderLocation());
        Assert.NotEqual(ProfileManager.GetDefaultProfilesFolderLocation(), ProfileManager.GetPortableProfilesFolderLocation());
    }
}
