using System.Windows;
using Pickleball.Shared.Data;
using WpfPaddles.Pages;

namespace WpfPaddles;

public partial class MainWindow : Window
{
    private readonly IDapperPaddleCatalog _paddleCatalog = new DapperPaddleCatalog();

    public MainWindow()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        RootFrame.Navigate(new PaddlesPage(_paddleCatalog));
    }
}
