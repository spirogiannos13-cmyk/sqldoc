using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.Sql;

namespace SqlDoctor.App;

public partial class AddServerWindow : Window
{
    public ServerEntry? CreatedServer { get; private set; }

    private readonly ServerEntry? _existingServer;
    private bool _isSelectingDiscoveredServer;
    private bool _discoveryRunning;

    public AddServerWindow(ServerEntry? existingServer = null)
    {
        InitializeComponent();
        _existingServer = existingServer;

        if (_existingServer is not null)
        {
            Title = "Edit SQL Server";
            DisplayNameBox.Text = _existingServer.Name;

            var savedAddress = _existingServer.Address;
            var slashIndex = savedAddress.IndexOf('\\');
            if (slashIndex >= 0)
            {
                ServerAddressBox.Text = savedAddress[..slashIndex];
                InstanceNameBox.Text = savedAddress[(slashIndex + 1)..].Split(',')[0];
            }
            else
            {
                ServerAddressBox.Text = savedAddress.Split(',')[0];
            }

            var commaIndex = savedAddress.LastIndexOf(',');
            if (commaIndex > 0 && int.TryParse(savedAddress[(commaIndex + 1)..], out var savedPort))
                PortBox.Text = savedPort.ToString();

            EnvironmentBox.SelectedItem = EnvironmentBox.Items
                .OfType<ComboBoxItem>()
                .FirstOrDefault(item => string.Equals(item.Content?.ToString(), _existingServer.Environment, StringComparison.OrdinalIgnoreCase))
                ?? EnvironmentBox.Items[0];
        }
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        await DiscoverServersAsync();
    }

    private async void DiscoverServers_Click(object sender, RoutedEventArgs e)
    {
        await DiscoverServersAsync();
    }

    private async Task DiscoverServersAsync()
    {
        if (_discoveryRunning)
            return;

        _discoveryRunning = true;
        DiscoveryStatusText.Text = "Searching the network for visible SQL Server instances…";
        DiscoveryStatusText.Foreground = new System.Windows.Media.SolidColorBrush(
            (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#E6AD4F"));

        try
        {
            // SQL Browser discovery can take several seconds, so keep it off the UI thread.
            var discovered = await Task.Run(() =>
            {
                var table = SqlDataSourceEnumerator.Instance.GetDataSources();
                var results = new List<(string Server, string Instance, string Version)>();

                foreach (DataRow row in table.Rows)
                {
                    var server = row["ServerName"]?.ToString()?.Trim();
                    var instance = row["InstanceName"]?.ToString()?.Trim() ?? string.Empty;
                    var version = row.Table.Columns.Contains("Version")
                        ? row["Version"]?.ToString() ?? string.Empty
                        : string.Empty;

                    if (!string.IsNullOrWhiteSpace(server))
                        results.Add((server, instance, version));
                }

                return results
                    .GroupBy(item => $"{item.Server}\\{item.Instance}", StringComparer.OrdinalIgnoreCase)
                    .Select(group => group.First())
                    .OrderBy(item => item.Server, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(item => item.Instance, StringComparer.OrdinalIgnoreCase)
                    .ToList();
            });

            DiscoveredServersList.Items.Clear();
            foreach (var item in discovered)
            {
                var display = string.IsNullOrWhiteSpace(item.Instance)
                    ? item.Server
                    : $"{item.Server}\\{item.Instance}";
                DiscoveredServersList.Items.Add(display);
            }

            DiscoveredServersList.Visibility = discovered.Count > 0
                ? Visibility.Visible
                : Visibility.Collapsed;

            if (discovered.Count == 0)
            {
                DiscoveryStatusText.Text = "No SQL Server instances found. You can still type a server name manually.";
                DiscoveryStatusText.Foreground = new System.Windows.Media.SolidColorBrush(
                    (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#E6AD4F"));
            }
            else
            {
                DiscoveryStatusText.Text = $"{discovered.Count} visible SQL Server instance(s) found. Click one below to select it.";
                DiscoveryStatusText.Foreground = new System.Windows.Media.SolidColorBrush(
                    (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#58DDA5"));
            }
        }
        catch (Exception ex)
        {
            DiscoveryStatusText.Text = "Discovery could not run. Check SQL Browser/network settings, or enter the server manually.";
            DiscoveryStatusText.Foreground = new System.Windows.Media.SolidColorBrush(
                (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#E6AD4F"));
            System.Diagnostics.Debug.WriteLine($"SQL Server discovery failed: {ex}");
        }
        finally
        {
            _discoveryRunning = false;
        }
    }

    private void DiscoveredServersList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isSelectingDiscoveredServer || DiscoveredServersList.SelectedItem is not string selected)
            return;

        _isSelectingDiscoveredServer = true;
        try
        {
            var slashIndex = selected.IndexOf('\\');
            if (slashIndex >= 0)
            {
                ServerAddressBox.Text = selected[..slashIndex];
                InstanceNameBox.Text = selected[(slashIndex + 1)..];
            }
            else
            {
                ServerAddressBox.Text = selected;
                InstanceNameBox.Text = string.Empty;
            }

            if (string.IsNullOrWhiteSpace(DisplayNameBox.Text) ||
                DisplayNameBox.Text == "My SQL Server")
                DisplayNameBox.Text = selected;

            // Collapse the discovered-instances picker after the user chooses an entry.
            DiscoveredServersList.Visibility = Visibility.Collapsed;
            DiscoveryStatusText.Text = $"Selected: {selected}";
            DiscoveryStatusText.Foreground = new System.Windows.Media.SolidColorBrush(
                (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#58DDA5"));
            DiscoveredServersList.SelectedItem = null;
        }
        finally
        {
            _isSelectingDiscoveredServer = false;
        }
    }

    private void AuthenticationBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (SqlCredentialsPanel is null || AuthenticationBox.SelectedIndex < 0)
            return;

        SqlCredentialsPanel.Visibility = AuthenticationBox.SelectedIndex == 1
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    private void TestConnection_Click(object sender, RoutedEventArgs e)
    {
        if (!ValidateRequiredFields())
            return;

        TestResultText.Foreground = new System.Windows.Media.SolidColorBrush(
            (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#58DDA5"));
        TestResultText.Text = "✓ Demo check passed. A real SQL Server connection is not attempted in this milestone.";
    }

    private void SaveServer_Click(object sender, RoutedEventArgs e)
    {
        if (!ValidateRequiredFields())
            return;

        var address = ServerAddressBox.Text.Trim();
        var instance = InstanceNameBox.Text.Trim();
        if (!string.IsNullOrWhiteSpace(instance))
            address += "\\" + instance;
        if (int.TryParse(PortBox.Text, out var port) && port != 1433)
            address += "," + port;

        var environment = (EnvironmentBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Other";
        var displayName = DisplayNameBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(displayName))
            displayName = address;

        CreatedServer = new ServerEntry(displayName, address,
            _existingServer?.Version ?? "Not detected", environment,
            _existingServer?.Status ?? "PENDING", _existingServer?.LastChecked ?? "Not checked");
        DialogResult = true;
    }

    private bool ValidateRequiredFields()
    {
        if (string.IsNullOrWhiteSpace(ServerAddressBox.Text))
        {
            MessageBox.Show(this, "Enter a server address.", "Missing information", MessageBoxButton.OK, MessageBoxImage.Warning);
            ServerAddressBox.Focus();
            return false;
        }

        if (AuthenticationBox.SelectedIndex == 1 &&
            (string.IsNullOrWhiteSpace(UsernameBox.Text) || string.IsNullOrEmpty(PasswordInput.Password)))
        {
            MessageBox.Show(this, "Enter both username and password for SQL Server Authentication.", "Missing credentials", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (!int.TryParse(PortBox.Text, out var port) || port is < 1 or > 65535)
        {
            MessageBox.Show(this, "Enter a valid TCP port (1–65535).", "Invalid port", MessageBoxButton.OK, MessageBoxImage.Warning);
            PortBox.Focus();
            return false;
        }

        return true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
