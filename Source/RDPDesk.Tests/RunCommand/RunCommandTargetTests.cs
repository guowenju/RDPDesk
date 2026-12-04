using RDPDesk.Models.RunCommand;
using Xunit;
namespace RDPDesk.Tests.RunCommand;
public class RunCommandTargetTests
{
    [Theory]
    [InlineData("10.0.0.1", RunCommandTargetKind.Host)]
    [InlineData("10.0.0.1:3390", RunCommandTargetKind.Host)]
    [InlineData("2001:db8::1", RunCommandTargetKind.Host)]
    [InlineData("[2001:db8::1]:3389", RunCommandTargetKind.Host)]
    [InlineData("server.example", RunCommandTargetKind.Host)]
    [InlineData("server01", RunCommandTargetKind.Hostname)]
    [InlineData("https://server.example/path", RunCommandTargetKind.URL)]
    [InlineData("10.0.0.0/24", RunCommandTargetKind.None)]
    [InlineData("10.0.0.1;10.0.0.2", RunCommandTargetKind.None)]
    [InlineData("10.0.0.1-100", RunCommandTargetKind.None)]
    [InlineData("00:11:22:33:44:55", RunCommandTargetKind.None)]
    [InlineData("80-90/tcp", RunCommandTargetKind.None)]
    [InlineData("server:65536", RunCommandTargetKind.None)]
    [InlineData("[2001:db8::1]:0", RunCommandTargetKind.None)]
    [InlineData("", RunCommandTargetKind.None)]
    [InlineData(null, RunCommandTargetKind.None)]
    public void OnlySingleRemoteTargetsAreSuggested(string input, RunCommandTargetKind kind) =>
        Assert.Equal(kind, RunCommandTarget.GetKind(input));
}
