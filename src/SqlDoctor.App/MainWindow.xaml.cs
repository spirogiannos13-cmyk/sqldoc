using System.Windows;
using System.Windows.Controls;

namespace SqlDoctor.App;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        LastUpdatedText.Text = DateTime.Now.ToString("HH:mm");
    }
}
