using RDPDesk.Documentation;
using RDPDesk.Localization.Resources;
using RDPDesk.Settings;
using RDPDesk.Utilities;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Data;
using System.Windows.Input;

namespace RDPDesk.ViewModels;

/// <summary>
/// View model for the About view.
/// </summary>
public class AboutViewModel : ViewModelBase
{
    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="AboutViewModel"/> class.
    /// </summary>
    public AboutViewModel()
    {
        LibrariesView = CollectionViewSource.GetDefaultView(LibraryManager.List);
        LibrariesView.SortDescriptions.Add(new SortDescription(nameof(LibraryInfo.Name), ListSortDirection.Ascending));


        ResourcesView = CollectionViewSource.GetDefaultView(ResourceManager.List);
        ResourcesView.SortDescriptions.Add(new SortDescription(nameof(ResourceInfo.Name), ListSortDirection.Ascending));
    }

    #endregion

    #region Variables

    /// <summary>
    /// Gets the application version string.
    /// </summary>
    public string Version => $"{Strings.Version} {AssemblyManager.Current.Version}";

    /// <summary>
    /// Gets the text indicating who developed and maintains the application.
    /// </summary>
    public string DevelopedByText =>
        Strings.RDPDeskAttribution;

    /// <summary>
    /// Gets the collection view for the list of used libraries.
    /// </summary>
    public ICollectionView LibrariesView { get; }

    /// <summary>
    /// Gets or sets the currently selected library information.
    /// </summary>
    public LibraryInfo SelectedLibraryInfo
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

    /// <summary>
    /// Gets the collection view for the list of used resources.
    /// </summary>
    public ICollectionView ResourcesView { get; }

    /// <summary>
    /// Gets or sets the currently selected resource information.
    /// </summary>
    public ResourceInfo SelectedResourceInfo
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

    #endregion

    public UpdateViewModel Updates => UpdateViewModel.Current;

    #region Commands & Actions

    /// <summary>
    /// Gets the command to open the website.
    /// </summary>
    public ICommand OpenWebsiteCommand => new RelayCommand(OpenWebsiteAction);

    /// <summary>
    /// Action to open the website.
    /// </summary>
    /// <param name="url">The URL to open.</param>
    private static void OpenWebsiteAction(object url)
    {
        ExternalProcessStarter.OpenUrl((string)url);
    }

    /// <summary>
    /// Gets the command to open the license folder.
    /// </summary>
    public ICommand OpenLicenseFolderCommand => new RelayCommand(_ => OpenLicenseFolderAction());

    /// <summary>
    /// Action to open the license folder.
    /// </summary>
    private void OpenLicenseFolderAction()
    {
        Process.Start("explorer.exe", LibraryManager.GetLicenseLocation());
    }

    #endregion

}
