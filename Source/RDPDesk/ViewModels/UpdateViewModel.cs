using RDPDesk.Localization.Resources;
using RDPDesk.Models.Updates;
using RDPDesk.Settings;
using RDPDesk.Utilities;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Input;

namespace RDPDesk.ViewModels;

/// <summary>Shared update state for About, settings and the startup check.</summary>
public class UpdateViewModel : ViewModelBase
{
    public static UpdateViewModel Current { get; } = new();
    private static readonly HttpClient Client = new() { Timeout = TimeSpan.FromSeconds(20) };

    public bool IsCheckingForUpdates
    {
        get;
        private set { field = value; OnPropertyChanged(); CommandManager.InvalidateRequerySuggested(); }
    }

    public string UpdateStatus
    {
        get;
        private set { field = value; OnPropertyChanged(); }
    }

    public string UpdateDownloadUrl
    {
        get;
        private set { field = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsUpdateAvailable)); CommandManager.InvalidateRequerySuggested(); }
    }

    public bool IsUpdateAvailable => !string.IsNullOrEmpty(UpdateDownloadUrl);
    public ICommand CheckForUpdatesCommand => new RelayCommand(async _ => await CheckAsync(), _ => !IsCheckingForUpdates);
    public ICommand DownloadUpdateCommand => new RelayCommand(_ => ExternalProcessStarter.OpenUrl(UpdateDownloadUrl), _ => IsUpdateAvailable && !IsCheckingForUpdates);
    public ICommand CheckAtStartupCommand => new RelayCommand(async _ =>
    {
        if (PolicyManager.Current?.Update_CheckForUpdatesAtStartup ?? SettingsManager.Current.Update_CheckForUpdatesAtStartup)
            await CheckAsync();
    });

    public void Reset()
    {
        if (IsCheckingForUpdates)
            return;
        UpdateStatus = null;
        UpdateDownloadUrl = null;
    }

    private async Task CheckAsync()
    {
        if (IsCheckingForUpdates)
            return;
        IsCheckingForUpdates = true;
        UpdateDownloadUrl = null;
        UpdateStatus = Strings.UpdateChecking;
        try
        {
            var release = await new ReleaseChecker(Client).CheckAsync(includePreReleases: SettingsManager.Current.Update_CheckForPreReleases);
            if (release == null)
                UpdateStatus = Strings.UpdateNoRelease;
            else if (release.ParsedVersion > AssemblyManager.Current.Version)
            {
                UpdateStatus = string.Format(Strings.UpdateAvailableVersion, release.Prerelease ? release.Tag : release.ParsedVersion.ToString());
                UpdateDownloadUrl = release.DownloadUrl;
            }
            else
                UpdateStatus = Strings.UpdateCurrent;
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or FormatException or System.Text.Json.JsonException)
        {
            UpdateStatus = Strings.UpdateCheckFailed;
        }
        finally
        {
            IsCheckingForUpdates = false;
        }
    }
}
