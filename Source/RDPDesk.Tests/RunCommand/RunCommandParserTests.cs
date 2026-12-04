using RDPDesk.Models;
using RDPDesk.Models.RunCommand;
using Xunit;
namespace RDPDesk.Tests.RunCommand;
public class RunCommandParserTests
{
    private static readonly RunCommandDefinition[] Commands =
    [new() { Application = ApplicationName.RemoteDesktop, Command = "rdp", Aliases = ["remotedesktop"], SupportsTarget = true, SupportsProfile = true }];
    [Theory]
    [InlineData("rdp server01", "server01")]
    [InlineData(" RDP 10.0.0.1:3390", "10.0.0.1:3390")]
    [InlineData("remotedesktop [2001:db8::1]:3389", "[2001:db8::1]:3389")]
    [InlineData("rdp https://server.example/path", "server.example")]
    public void ParsesSingleTarget(string input, string target)
    {
        var result = RunCommandParser.Parse(input, Commands);
        Assert.Equal(RunCommandParseError.None, result.Error);
        Assert.Equal(target, result.Target);
        Assert.Equal(ApplicationName.RemoteDesktop, result.Command.Application);
        Assert.Null(result.ProfileName);
    }
    [Theory]
    [InlineData("rdp @Office Server", "Office Server")]
    [InlineData("rdp @\"Office Server\"", "Office Server")]
    [InlineData("rdp @\"Office Server", "Office Server")]
    public void ProfilesKeepSpacesAndAllowCompletion(string input, string name)
    {
        var result = RunCommandParser.Parse(input, Commands);
        Assert.Equal(name, result.ProfileName);
        Assert.Equal("@" + name, result.CurrentWord);
        Assert.Equal(RunCommandSyntaxPartKind.Profile, result.CurrentSyntaxPart);
        Assert.Equal(RunCommandParseError.None, result.Error);
        Assert.Null(result.Target);
    }
    [Theory]
    [InlineData("rdp server 443", RunCommandParseError.UnknownArgument)]
    [InlineData("rdp @\"Office\" extra", RunCommandParseError.UnknownArgument)]
    [InlineData("rdp @", RunCommandParseError.MissingProfileName)]
    [InlineData("ping host", RunCommandParseError.UnknownCommand)]
    [InlineData("dns host", RunCommandParseError.UnknownCommand)]
    [InlineData("portscan host", RunCommandParseError.UnknownCommand)]
    [InlineData("", RunCommandParseError.Empty)]
    [InlineData(null, RunCommandParseError.Empty)]
    public void RejectsInvalidInput(string input, RunCommandParseError error) =>
        Assert.Equal(error, RunCommandParser.Parse(input, Commands).Error);
    [Fact]
    public void EmptyTargetKeepsCompletionPrefix()
    {
        var result = RunCommandParser.Parse("rdp ", Commands);
        Assert.Equal(RunCommandPosition.Target, result.Position);
        Assert.Equal("rdp ", result.InputBeforeCurrentWord);
        Assert.Null(result.Target);
    }
}
