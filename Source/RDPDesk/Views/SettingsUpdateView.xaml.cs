using RDPDesk.ViewModels;

namespace RDPDesk.Views;

public partial class SettingsUpdateView
{
    public SettingsUpdateView()
    {
        InitializeComponent();
        DataContext = new SettingsUpdateViewModel();
    }
}
