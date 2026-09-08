using System.Windows;
using ProfileDesk.App.ViewModels;

namespace ProfileDesk.App;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel(App.StartupPage);
        StateChanged += OnStateChanged;

        var nav = App.StartupPage switch
        {
            "proxies" => NavProxies,
            "actions" => NavActions,
            "tasks" => NavTasks,
            "logger" => NavLogger,
            "templates" => NavTemplates,
            "settings" => NavSettings,
            _ => NavAccounts,
        };
        nav.IsChecked = true;
        Title = App.AppName;
        BrandText.Text = App.AppName;
    }

    private void OnStateChanged(object? sender, EventArgs e)
    {
        MaximizeButton.Content = WindowState == WindowState.Maximized ? "\uE923" : "\uE922";
        MaximizeButton.ToolTip = WindowState == WindowState.Maximized ? "Restore" : "Maximize";
    }

    private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    private void Maximize_Click(object sender, RoutedEventArgs e) =>
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
