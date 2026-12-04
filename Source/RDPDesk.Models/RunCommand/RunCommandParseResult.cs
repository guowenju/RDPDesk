namespace RDPDesk.Models.RunCommand;

public sealed class RunCommandParseResult
{
    public RunCommandDefinition Command { get; init; }
    public string CommandText { get; init; } = string.Empty;
    public string Target { get; init; }
    public string ProfileName { get; init; }
    public RunCommandPosition Position { get; init; }
    public string CurrentWord { get; init; } = string.Empty;
    public string InputBeforeCurrentWord { get; init; } = string.Empty;
    public RunCommandParseError Error { get; init; }
    public string ErrorValue { get; init; }
    public RunCommandSyntaxPartKind? CurrentSyntaxPart =>
        Command == null || Position == RunCommandPosition.Command ? null :
        ProfileName != null ? RunCommandSyntaxPartKind.Profile :
        Position == RunCommandPosition.Target ? RunCommandSyntaxPartKind.Target : null;
}
