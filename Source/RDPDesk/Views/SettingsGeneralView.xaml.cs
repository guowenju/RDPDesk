using RDPDesk.ViewModels;

namespace RDPDesk.Views;

public partial class SettingsGeneralView
{
    private readonly SettingsGeneralViewModel _viewModel = new();

    public SettingsGeneralView()
    {
        InitializeComponent();
        DataContext = _viewModel;
    }
}