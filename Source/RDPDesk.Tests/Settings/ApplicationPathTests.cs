using System.IO;
using RDPDesk.Utilities;
using Xunit;

namespace RDPDesk.Tests.Settings;

public class ApplicationPathTests
{
    [Theory]
    [InlineData("RDPDesk.dll")]
    [InlineData("lib/RDPDesk.dll")]
    [InlineData("LIB/RDPDesk.dll")]
    public void InstallationPathsRemainBesideExecutable(string assemblyRelativePath)
    {
        var root = Path.Combine(Path.GetTempPath(), "RDPDesk layout with spaces");
        var actual = ApplicationPathHelper.GetApplicationDirectory(Path.Combine(root, assemblyRelativePath));

        Assert.Equal(root, actual);
    }

    [Fact]
    public void FlatInstallationNamedLibKeepsItsOwnDirectory()
    {
        var temporary = Directory.CreateTempSubdirectory("RDPDesk-layout-");
        var root = Directory.CreateDirectory(Path.Combine(temporary.FullName, "lib")).FullName;
        var appHost = Path.Combine(root, "RDPDesk.exe");
        try
        {
            File.WriteAllText(appHost, "");
            Assert.Equal(root, ApplicationPathHelper.GetApplicationDirectory(Path.Combine(root, "RDPDesk.dll")));
        }
        finally
        {
            File.Delete(appHost);
            Directory.Delete(root);
            temporary.Delete();
        }
    }
}
