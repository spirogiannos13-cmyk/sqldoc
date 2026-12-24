using System.Windows;
using System.Windows.Controls;

namespace SqlDoctor.App;

public partial class AddServerWindow : Window
{
    public ServerEntry? CreatedServer { get; private set; }

    private readonly ServerEntry? _existingServer;

    public AddServerWindow(ServerEntry? existingServer = null)
    {
        InitializeComponent();
        _existingServer = existingServer;

        if (_existingServer is not null)
        {
            Title = "Edit SQL Server";
            DisplayNameBox.Text = _existingServer.Name;
            ServerAddressBox.Text = _existingServer.Address;
            InstanceNameBox.Text = string.Empty;
            EnvironmentBox.SelectedItem = EnvironmentBox.Items
                .OfType<ComboBoxItem>()
                .FirstOrDefault(item => string.Equals(item.Content?.ToString(), _existingServer.Environment, StringComparison.OrdinalIgnoreCase))
                ?? EnvironmentBox.Items[0];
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
