using RDPDesk.Models;
using RDPDesk.Profiles;

namespace RDPDesk;

/// <summary>
///     Kind of a suggestion in the run command dialog.
/// </summary>
public enum RunCommandSuggestionKind
{
    Command, Profile, History, Target, Clipboard, Example
}

/// <summary>
///     Suggestion in the run command dialog.
/// </summary>
public sealed class RunCommandSuggestion
{
    public RunCommandSuggestionKind Kind { get; init; }

    /// <summary>
    ///     Application of the suggestion (for the icon), <see cref="ApplicationName.None" /> for the settings.
    /// </summary>
    public ApplicationName Application { get; init; }

    public string Title { get; init; }

    /// <summary>
    ///     Typed text that is highlighted in the title and description.
    /// </summary>
    public string Highlight { get; init; }

    /// <summary>
    ///     Header of the group in the list (e.g. "Recent"), null for no header.
    /// </summary>
    public string Group { get; init; }

    /// <summary>
    ///     Second line (e.g. group and host of a profile).
    /// </summary>
    public string Description { get; init; }

    /// <summary>
    ///     Text on the right (e.g. "@name" of a profile).
    /// </summary>
    public string Info { get; init; }

    /// <summary>
    ///     Input after completing the suggestion (Tab) and that is run (Enter).
    /// </summary>
    public string CompletionText { get; init; }

    /// <summary>
    ///     Profile to run (<see cref="RunCommandSuggestionKind.Profile" />).
    /// </summary>
    public ProfileInfo Profile { get; init; }
}
