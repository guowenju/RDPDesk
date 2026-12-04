using System;
using System.ComponentModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using RDPDesk.Localization;
using RDPDesk.Models;
using RDPDesk.Settings;
using RDPDesk.Utilities;
using RDPDesk.Views;

namespace RDPDesk.ViewModels;

public class SettingsViewModel : ViewModelBase
{


    public int SelectedTabIndex
    {
        get;
        set
        {
            if (value == field)
                return;

            field = value;
            OnPropertyChanged();
        }
    }

    public ICollectionView SettingsViews { get; private set; }

    private SettingsName _searchLastSelectedSettingsName;

    public string Search
    {
        get;
        set
        {
            if (value == field)
                return;

            field = value;

            // Store the current selected settings view name
            if (SelectedSettingsView != null)
                _searchLastSelectedSettingsName = SelectedSettingsView.Name;

            // Refresh (apply filter)
            SettingsViews.Refresh();

            // Try to select the last selected application
            if (!SettingsViews.IsEmpty && SelectedSettingsView == null)
                SelectedSettingsView =
                    SettingsViews.Cast<SettingsViewInfo>()
                        .FirstOrDefault(x => x.Name == _searchLastSelectedSettingsName) ??
                    SettingsViews.Cast<SettingsViewInfo>().FirstOrDefault();

            // Show note if nothing was found
            SearchNothingFound = SettingsViews.IsEmpty;

            OnPropertyChanged();
        }
    }

    public bool SearchNothingFound
    {
        get;
        set
        {
            if (value == field)
                return;

            field = value;
            OnPropertyChanged();
        }
    }

    public UserControl SettingsContent
    {
        get;
        private set
        {
            if (Equals(value, field))
                return;

            field = value;
            OnPropertyChanged();
        }
    }

    public SettingsViewInfo SelectedSettingsView
    {
        get;
        set
        {
            if (value == field)
                return;

            if (value != null)
                ChangeSettingsContent(value);

            field = value;
            OnPropertyChanged();
        }
    }

    private SettingsGeneralView _settingsGeneralView;
    private SettingsWindowView _settingsWindowView;
    private SettingsAppearanceView _settingsAppearanceView;
    private SettingsLanguageView _settingsLanguageView;
    private SettingsHotkeysView _settingsHotKeysView;
    private SettingsAutostartView _settingsAutostartView;
    private SettingsSettingsView _settingsSettingsView;
    private SettingsProfilesView _settingsProfilesView;
    private SettingsUpdateView _settingsUpdateView;
    private RemoteDesktopSettingsView _remoteDesktopSettingsView;



    public SettingsViewModel()
    {
        LoadSettings();
    }

    private void LoadSettings()
    {
        SettingsViews = new CollectionViewSource { Source = SettingsViewManager.List }.View;
        SettingsViews.GroupDescriptions.Add(new PropertyGroupDescription(nameof(SettingsViewInfo.Group)));
        SettingsViews.SortDescriptions.Add(new SortDescription(nameof(SettingsViewInfo.Name),
            ListSortDirection.Ascending));
        SettingsViews.Filter = o =>
        {
            if (string.IsNullOrEmpty(Search))
                return true;

            if (o is not SettingsViewInfo info)
                return false;

            var regex = new Regex(@" |-");

            var search = regex.Replace(Search, "");

            // Search by TranslatedName and Name
            return regex.Replace(ResourceTranslator.Translate(ResourceIdentifier.SettingsName, info.Name), "")
                .IndexOf(search, StringComparison.OrdinalIgnoreCase) > -1 || regex.Replace(info.Name.ToString(), "")
                .IndexOf(search, StringComparison.OrdinalIgnoreCase) > -1;
        };
    }



    public ICommand ClearSearchCommand => new RelayCommand(_ => ClearSearchAction());

    private void ClearSearchAction()
    {
        Search = string.Empty;
    }



    public void ChangeSettingsView(ApplicationName applicationName)
    {
        if (SettingsViews.IsEmpty)
            return;

        // Try to find application in (filtered) settings views
        var selectedApplicationSettingsView = SettingsViews.Cast<SettingsViewInfo>()
            .FirstOrDefault(x => x.Name.ToString() == applicationName.ToString());

        // Update selected settings view if application is found in (filtered) settings views
        if (selectedApplicationSettingsView != null)
            SelectedSettingsView = selectedApplicationSettingsView;

        // Set default settings view
        SelectedSettingsView ??= SettingsViews.Cast<SettingsViewInfo>().FirstOrDefault();
    }

    private void ChangeSettingsContent(SettingsViewInfo settingsViewInfo)
    {
        switch (settingsViewInfo.Name)
        {
            case SettingsName.General:
                _settingsGeneralView ??= new SettingsGeneralView();

                SettingsContent = _settingsGeneralView;
                break;
            case SettingsName.Window:
                _settingsWindowView ??= new SettingsWindowView();

                SettingsContent = _settingsWindowView;
                break;
            case SettingsName.Appearance:
                _settingsAppearanceView ??= new SettingsAppearanceView();

                SettingsContent = _settingsAppearanceView;
                break;
            case SettingsName.Language:
                _settingsLanguageView ??= new SettingsLanguageView();

                SettingsContent = _settingsLanguageView;
                break;
            case SettingsName.HotKeys:
                _settingsHotKeysView ??= new SettingsHotkeysView();

                SettingsContent = _settingsHotKeysView;
                break;
            case SettingsName.Autostart:
                _settingsAutostartView ??= new SettingsAutostartView();

                SettingsContent = _settingsAutostartView;
                break;
            case SettingsName.Update:
                _settingsUpdateView ??= new SettingsUpdateView();
                SettingsContent = _settingsUpdateView;
                break;
            case SettingsName.Settings:
                _settingsSettingsView ??= new SettingsSettingsView();

                SettingsContent = _settingsSettingsView;
                break;
            case SettingsName.Profiles:
                _settingsProfilesView ??= new SettingsProfilesView();

                SettingsContent = _settingsProfilesView;
                break;
            case SettingsName.RemoteDesktop:
                _remoteDesktopSettingsView ??= new RemoteDesktopSettingsView();

                SettingsContent = _remoteDesktopSettingsView;
                break;
        }
    }


}
