using System;
using System.Collections.Generic;
using System.Linq;

namespace RDPDesk.Models.RunCommand;

/// <summary>
///     Command of the run command dialog (e.g. "rdp"), which opens an application or the
///     settings.
/// </summary>
public sealed class RunCommandDefinition
{
    /// <summary>
    ///     Whether the command opens an application or the settings.
    /// </summary>
    public RunCommandType Type { get; init; }

    /// <summary>
    ///     Application to open (<see cref="ApplicationName.None" /> for the settings).
    /// </summary>
    public ApplicationName Application { get; init; }

    /// <summary>
    ///     Command (lowercase, e.g. "rdp").
    /// </summary>
    public string Command { get; init; }

    /// <summary>
    ///     Short forms of the command (lowercase, e.g. "remotedesktop").
    /// </summary>
    public IReadOnlyList<string> Aliases { get; init; } = [];

    /// <summary>
    ///     The command accepts a target (a remote desktop host).
    /// </summary>
    public bool SupportsTarget { get; init; }

    /// <summary>
    ///     The command accepts a profile ("@name") instead of a target.
    /// </summary>
    public bool SupportsProfile { get; init; }

    /// <summary>
    ///     Parts of the syntax of the arguments for the hint (e.g. "&lt;Host&gt;",
    ///     "@&lt;Profile&gt;"), empty if there are none.
    /// </summary>
    public IReadOnlyList<RunCommandSyntaxPart> SyntaxParts { get; init; } = [];

    /// <summary>
    ///     Syntax of the arguments (e.g. "&lt;Host&gt; | @&lt;Profile&gt;", or
    ///     "[@&lt;Profile&gt;]" without a target), empty if there are none.
    /// </summary>
    public string Syntax => string.Join(" ",
        SyntaxParts.Select(x => x.Kind == RunCommandSyntaxPartKind.Profile && SupportsTarget ? $"| {x.Text}" : x.Text));

    /// <summary>
    ///     Checks if the text is the command or one of its aliases (case-insensitive).
    /// </summary>
    /// <param name="text">Command text.</param>
    /// <returns>True if the text matches.</returns>
    public bool Matches(string text)
    {
        return string.Equals(Command, text, StringComparison.OrdinalIgnoreCase) ||
               Aliases.Any(x => string.Equals(x, text, StringComparison.OrdinalIgnoreCase));
    }
}
