using RDPDesk.Models;
using RDPDesk.Settings;
using Xunit;

namespace RDPDesk.Tests.Settings;

[CollectionDefinition("Dialog airspace", DisableParallelization = true)]
public class DialogAirspaceCollection
{
}

[Collection("Dialog airspace")]
public class DialogAirspaceTests
{
    [Theory]
    [InlineData(ApplicationName.None, 0, false)]
    [InlineData(ApplicationName.None, 1, false)]
    [InlineData(ApplicationName.RemoteDesktop, 0, false)]
    [InlineData(ApplicationName.RemoteDesktop, 1, true)]
    [InlineData(ApplicationName.RemoteDesktop, 3, true)]
    public void DialogTemporarilyProtectsVisibleRdpSessions(ApplicationName application, int tabCount, bool protect)
    {
        var configuration = ConfigurationManager.Current;
        var previousApplication = configuration.CurrentApplication;
        var previousTabCount = configuration.RemoteDesktopTabCount;
        var previousFix = configuration.FixAirspace;
        try
        {
            configuration.CurrentApplication = application;
            configuration.RemoteDesktopTabCount = tabCount;
            configuration.FixAirspace = false;

            ConfigurationManager.OnDialogOpen();
            Assert.Equal(protect, configuration.FixAirspace);

            ConfigurationManager.OnDialogClose();
            Assert.False(configuration.FixAirspace);
        }
        finally
        {
            configuration.CurrentApplication = previousApplication;
            configuration.RemoteDesktopTabCount = previousTabCount;
            configuration.FixAirspace = previousFix;
        }
    }
}
