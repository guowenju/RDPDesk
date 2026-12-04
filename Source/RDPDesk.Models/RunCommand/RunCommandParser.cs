using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using RDPDesk.Utilities;

namespace RDPDesk.Models.RunCommand;

/// <summary>Parses an RDP target or a named profile; extra arguments are rejected.</summary>
public static partial class RunCommandParser
{
    [GeneratedRegex("(?:\"[^\"]*(?:\"|$)|[^\\s\"])+")]
    private static partial Regex WordRegex();

    public static RunCommandParseResult Parse(string input, IEnumerable<RunCommandDefinition> commands)
    {
        input = (input ?? string.Empty).TrimStart();
        var tokens = WordRegex().Matches(input).Select(x => x.Value).ToArray();
        if (tokens.Length == 0)
            return new RunCommandParseResult { Error = RunCommandParseError.Empty };

        var commandText = tokens[0];
        var command = commands.FirstOrDefault(x => x.Matches(commandText));
        var trailingSpace = char.IsWhiteSpace(input[^1]) && tokens[^1].Count(x => x == '"') % 2 == 0;
        if (command == null || tokens.Length == 1 && !trailingSpace)
            return new RunCommandParseResult
            {
                Command = command, CommandText = commandText, CurrentWord = commandText,
                Error = command == null ? RunCommandParseError.UnknownCommand : RunCommandParseError.None,
                ErrorValue = command == null ? commandText : null
            };

        var prefix = commandText + " ";
        if (tokens.Length == 1)
            return new RunCommandParseResult
            {
                Command = command, CommandText = commandText, Position = RunCommandPosition.Target,
                InputBeforeCurrentWord = prefix
            };

        var target = tokens[1].Replace("\"", string.Empty);
        if (target.StartsWith('@'))
        {
            var rest = input[(input.IndexOf('@') + 1)..].Trim();
            var closingQuote = rest.StartsWith('"') ? rest.IndexOf('"', 1) : -1;
            var name = closingQuote > 0 ? rest[1..closingQuote].Trim() : rest.Trim('"').Trim();
            var extra = closingQuote > 0 ? rest[(closingQuote + 1)..].Trim() : string.Empty;
            return new RunCommandParseResult
            {
                Command = command, CommandText = commandText, ProfileName = name,
                Position = RunCommandPosition.Target, CurrentWord = "@" + name,
                InputBeforeCurrentWord = prefix,
                Error = name.Length == 0 ? RunCommandParseError.MissingProfileName :
                    extra.Length > 0 ? RunCommandParseError.UnknownArgument : RunCommandParseError.None,
                ErrorValue = extra.Length > 0 ? extra : null
            };
        }

        if (InputConverter.TryGetHostFromUrl(target, out var host))
            target = host;
        return new RunCommandParseResult
        {
            Command = command, CommandText = commandText, Target = target,
            Position = tokens.Length == 2 && !trailingSpace ? RunCommandPosition.Target : RunCommandPosition.Complete,
            CurrentWord = trailingSpace ? string.Empty : target,
            InputBeforeCurrentWord = prefix,
            Error = tokens.Length > 2 ? RunCommandParseError.UnknownArgument : RunCommandParseError.None,
            ErrorValue = tokens.Length > 2 ? tokens[2] : null
        };
    }
}
