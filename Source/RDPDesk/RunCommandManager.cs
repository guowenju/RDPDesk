using RDPDesk.Localization;
using RDPDesk.Localization.Resources;
using RDPDesk.Models;
using RDPDesk.Models.RunCommand;
using RDPDesk.Profiles;
using RDPDesk.Settings;
using RDPDesk.Utilities;
using RDPDesk.Validators;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Windows.Controls;

namespace RDPDesk;
/// <summary>
///     Commands of the run command dialog: definitions, profiles, validation and the request to run.
/// </summary>
public static class RunCommandManager
{
    /// <summary>
    ///     Remote tools, which open the connect dialog for a target (instead of connecting directly).
    /// </summary>
    private static readonly HashSet<ApplicationName> ConnectDialogApplications = [ApplicationName.RemoteDesktop];
    /// <summary>
    ///     Gets the commands available in the RDP workspace.
    /// </summary>
    /// <returns>Available commands.</returns>
    public static IReadOnlyList<RunCommandDefinition> GetCommands()
    {
        return CreateCommands();
    }

    /// <summary>
    ///     Gets the translated name of the application (or settings) of a command.
    /// </summary>
    /// <param name = "command">Command.</param>
    /// <returns>Translated name.</returns>
    public static string GetTranslatedName(RunCommandDefinition command)
    {
        return command.Type == RunCommandType.Setting ? Strings.Settings : ResourceTranslator.Translate(ResourceIdentifier.ApplicationName, command.Application);
    }

    /// <summary>
    ///     Gets the profiles that are enabled for the application of a command.
    /// </summary>
    /// <param name = "command">Command.</param>
    /// <returns>Profiles, ordered by group and name.</returns>
    public static IEnumerable<ProfileInfo> GetProfiles(RunCommandDefinition command)
    {
        if (!command.SupportsProfile || ProfileManager.LoadedProfileFileData == null)
            return[];
        return ProfileManager.LoadedProfileFileData.Groups.SelectMany(x => x.Profiles).Where(x => x.IsEnabled(command.Application)).OrderBy(x => x.Group).ThenBy(x => x.Name);
    }

    /// <summary>
    ///     Gets the RDP command for a target typed without a command (e.g. "rdp 10.0.0.1" for
    ///     "10.0.0.1"). Only valid commands are returned (validated like the input).
    /// </summary>
    /// <param name = "target">Target (e.g. "10.0.0.1").</param>
    /// <param name = "commands">Available commands.</param>
    /// <param name = "kind">Kind of the target if it is already known, otherwise it is detected.</param>
    /// <returns>Commands with the input to run, in the default order of the kind of the target.</returns>
    public static IEnumerable<(RunCommandDefinition Command, string Text)> GetCommandsForTarget(string target, IReadOnlyList<RunCommandDefinition> commands, RunCommandTargetKind? kind = null)
    {
        var command = commands.FirstOrDefault(x => x.Application == ApplicationName.RemoteDesktop);
        if (command == null)
            yield break;
        var text = $"{command.Command} {target}";
        if (TryCreateRequest(RunCommandParser.Parse(text, commands), null, out _) == null)
            yield return (command, text);
    }

    /// <summary>
    ///     Checks if the request opens a dialog, so the run command dialog must be closed: the settings or the connect
    ///     dialog of a remote tool. Messages of the applications (e.g. an error or a confirmation) close the run command
    ///     dialog when they are shown (<see cref = "DialogHelper.DialogOpening"/>).
    /// </summary>
    /// <param name = "request">Request, or null for the settings.</param>
    /// <returns>True if the request opens a dialog.</returns>
    public static bool OpensDialog(ApplicationRequest request)
    {
        return request == null || request.Profile == null && !string.IsNullOrEmpty(request.Target) && ConnectDialogApplications.Contains(request.Application);
    }

    /// <summary>
    ///     Validates the input and creates the request to run.
    /// </summary>
    /// <param name = "result">Parsed input.</param>
    /// <param name = "profile">
    ///     Profile selected in the suggestions. If null, the profile is looked up by its name ("@name"), which must be
    ///     unique.
    /// </param>
    /// <param name = "request">Request to open the application, or null for the settings or on error.</param>
    /// <returns>Error message, or null if the input is valid.</returns>
    public static string TryCreateRequest(RunCommandParseResult result, ProfileInfo profile, out ApplicationRequest request)
    {
        request = null;
        // A profile selected in the suggestions is run with its settings, also if its name can't be typed (e.g. it
        // starts with a quote, which is parsed as a quoted name).
        if (profile != null && result.Command is { Type: RunCommandType.Application })
        {
            request = new ApplicationRequest(result.Command.Application)
            {
                Profile = profile
            };
            return null;
        }

        var error = GetParseErrorMessage(result);
        if (error != null)
            return error;
        if (result.Command.Type == RunCommandType.Setting)
            return null;
        // Profile ("@name" or selected in the suggestions)
        if (result.ProfileName != null)
        {
            if (profile == null)
            {
                // The profiles are not loaded until the (encrypted) profile file is unlocked.
                if (ConfigurationManager.Current.ProfileManagerShowUnlock)
                    return Strings.UnlockTheProfileFileMessage;
                // The name is compared like it is parsed (without surrounding whitespace and quotes).
                var profiles = GetProfiles(result.Command).Where(x => string.Equals(x.Name.Trim().Trim('"').Trim(), result.ProfileName, StringComparison.OrdinalIgnoreCase)).ToList();
                switch (profiles.Count)
                {
                    case 0:
                        return string.Format(Strings.ProfileXNotFound, result.ProfileName);
                    case> 1:
                        return string.Format(Strings.SeveralProfilesAreNamedXSelectOne, result.ProfileName);
                }

                profile = profiles[0];
            }

            request = new ApplicationRequest(result.Command.Application)
            {
                Profile = profile
            };
            return null;
        }

        // Only open the application.
        if (result.Target == null)
        {
            request = new ApplicationRequest(result.Command.Application);
            return null;
        }

        error = ValidateTarget(result);
        if (error != null)
            return error;
        request = CreateRequest(result);
        return null;
    }

    /// <summary>
    ///     Gets the message for a parse error.
    /// </summary>
    private static string GetParseErrorMessage(RunCommandParseResult result)
    {
        return result.Error switch
        {
            RunCommandParseError.None => null,
            RunCommandParseError.Empty => Strings.EnterACommand,
            RunCommandParseError.UnknownCommand => string.Format(Strings.UnknownCommandX, result.ErrorValue),

            RunCommandParseError.MissingProfileName => Strings.EnterTheNameOfAProfileAfterAt,
            RunCommandParseError.UnknownArgument => string.Format(Strings.UnknownArgumentX, result.ErrorValue),

            _ => throw new ArgumentOutOfRangeException(nameof(result), result.Error, null)};
    }

    /// <summary>
    ///     Validates the target and the second argument with the validators of the application's input fields.
    /// </summary>
    private static string ValidateTarget(RunCommandParseResult result)
    {
        return Validate(new RemoteDesktopHostnameAndPortValidator(), result.Target);
    }

    private static string Validate(ValidationRule validator, string value)
    {
        if (validator == null)
            return null;
        var validationResult = validator.Validate(value, CultureInfo.CurrentCulture);
        return validationResult.IsValid ? null : validationResult.ErrorContent as string;
    }

    /// <summary>
    ///     Creates the request with the options of the application.
    /// </summary>
    private static ApplicationRequest CreateRequest(RunCommandParseResult result)
    {
        var target = result.Target;
        if (InputConverter.TryGetHostFromUrl(target, out var host))
            target = host;
        return new ApplicationRequest(ApplicationName.RemoteDesktop)
        {
            Target = target
        };
    }

    private static List<RunCommandDefinition> CreateCommands()
    {
        return
        [
            new RunCommandDefinition
            {
                Type = RunCommandType.Application,
                Application = ApplicationName.RemoteDesktop,
                Command = "rdp",
                Aliases = ["remotedesktop"],
                SupportsTarget = true,
                SupportsProfile = true,
                SyntaxParts =
                [
                    new(RunCommandSyntaxPartKind.Target, Strings.Host, $"<{Strings.Host}>[:<{Strings.Port}>]"),
                    RunCommandSyntaxPart.Profile(Strings.Profile)
                ]
            }
        ];
    }
}
