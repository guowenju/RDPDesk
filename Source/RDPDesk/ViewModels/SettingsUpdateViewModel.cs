using RDPDesk.Settings;

namespace RDPDesk.ViewModels;

public class SettingsUpdateViewModel : ViewModelBase
{
    public UpdateViewModel Updates => UpdateViewModel.Current;
    public bool IsUpdateCheckManagedByPolicy => PolicyManager.Current?.Update_CheckForUpdatesAtStartup.HasValue == true;

    public bool CheckForUpdatesAtStartup
    {
        get => PolicyManager.Current?.Update_CheckForUpdatesAtStartup ?? SettingsManager.Current.Update_CheckForUpdatesAtStartup;
        set
        {
            if (IsUpdateCheckManagedByPolicy || value == CheckForUpdatesAtStartup)
                return;
            SettingsManager.Current.Update_CheckForUpdatesAtStartup = value;
            OnPropertyChanged();
        }
    }

    public bool CheckForPreReleases
    {
        get => SettingsManager.Current.Update_CheckForPreReleases;
        set
        {
            if (value == CheckForPreReleases)
                return;
            SettingsManager.Current.Update_CheckForPreReleases = value;
            Updates.Reset();
            OnPropertyChanged();
        }
    }
}
