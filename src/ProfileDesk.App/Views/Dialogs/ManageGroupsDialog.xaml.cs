using System.Windows;
using ProfileDesk.App.ViewModels;

namespace ProfileDesk.App.Views.Dialogs;

public partial class ManageGroupsDialog : Window
{
    public ManageGroupsDialog(ManageGroupsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    private void Close_Click(object sender, RoutedEventArgs e) => DialogResult = true;
}
