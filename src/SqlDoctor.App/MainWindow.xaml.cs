using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace SqlDoctor.App;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<ServerEntry> _servers = new();
    private readonly ObservableCollection<ServerEntry> _visibleServers = new();

    public MainWindow()
    {
        InitializeComponent();

        _servers.Add(new ServerEntry("SQL-PROD-01", "192.168.1.20\\MSSQLSERVER", "SQL Server 2022", "Production", "ONLINE", "Just now"));
        _servers.Add(new ServerEntry("SQL-REPORTS-02", "192.168.1.35\\REPORTS", "SQL Server 2019", "Reporting", "ONLINE", "2 min ago"));
        RefreshServerList();
    }

    private void DashboardNav_Click(object sender, RoutedEventArgs e)
    {
        DashboardView.Visibility = Visibility.Visible;
        ServersView.Visibility = Visibility.Collapsed;
        BreadcrumbText.Text = "Dashboard";
        DashboardNav.Background = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#18362F"));
        DashboardNav.Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#54DDA4"));
        ServersNav.ClearValue(Button.BackgroundProperty);
        ServersNav.ClearValue(Button.ForegroundProperty);
    }

    private void ServersNav_Click(object sender, RoutedEventArgs e)
    {
        DashboardView.Visibility = Visibility.Collapsed;
        ServersView.Visibility = Visibility.Visible;
        BreadcrumbText.Text = "Servers";
        ServersNav.Background = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#18362F"));
        ServersNav.Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#54DDA4"));
        DashboardNav.ClearValue(Button.BackgroundProperty);
        DashboardNav.ClearValue(Button.ForegroundProperty);
    }

    private void AddServer_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new AddServerWindow { Owner = this };
        if (dialog.ShowDialog() == true && dialog.CreatedServer is not null)
        {
            _servers.Add(dialog.CreatedServer);
            RefreshServerList();
            ServersNav_Click(this, new RoutedEventArgs());
        }
    }

    private void EditServer_Click(object sender, RoutedEventArgs e)
    {
        if (ServersList.SelectedItem is not ServerEntry selected)
        {
            MessageBox.Show(this, "Select a server first.", "SQL Doctor", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var dialog = new AddServerWindow(selected) { Owner = this };
        if (dialog.ShowDialog() == true && dialog.CreatedServer is not null)
        {
            var index = _servers.IndexOf(selected);
            if (index >= 0)
                _servers[index] = dialog.CreatedServer;
            RefreshServerList();
        }
    }

    private void RemoveServer_Click(object sender, RoutedEventArgs e)
    {
        if (ServersList.SelectedItem is not ServerEntry selected)
        {
            MessageBox.Show(this, "Select a server first.", "SQL Doctor", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var answer = MessageBox.Show(this, $"Remove '{selected.Name}' from the local demo list?", "Remove server", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer == MessageBoxResult.Yes)
        {
            _servers.Remove(selected);
            RefreshServerList();
        }
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => RefreshServerList();

    private void RefreshServerList()
    {
        var query = SearchBox?.Text?.Trim() ?? string.Empty;
        _visibleServers.Clear();
        foreach (var server in _servers.Where(s =>
                     string.IsNullOrWhiteSpace(query) ||
                     s.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                     s.Address.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                     s.Environment.Contains(query, StringComparison.OrdinalIgnoreCase)))
        {
            _visibleServers.Add(server);
        }

        if (ServersList is not null)
            ServersList.ItemsSource = _visibleServers;

        if (TotalServersText is not null) TotalServersText.Text = _servers.Count.ToString("00");
        if (OnlineServersText is not null) OnlineServersText.Text = _servers.Count(s => s.Status == "ONLINE").ToString("00");
        if (OfflineServersText is not null) OfflineServersText.Text = _servers.Count(s => s.Status != "ONLINE").ToString("00");
        if (ServerCountText is not null) ServerCountText.Text = $"{_servers.Count} servers registered · Demo data";
    }
}

public sealed class ServerEntry
{
    public ServerEntry(string name, string address, string version, string environment, string status, string lastChecked)
    {
        Name = name;
        Address = address;
        Version = version;
        Environment = environment;
        Status = status;
        LastChecked = lastChecked;
    }

    public string Name { get; }
    public string Address { get; }
    public string Version { get; }
    public string Environment { get; }
    public string Status { get; }
    public string LastChecked { get; }
}
