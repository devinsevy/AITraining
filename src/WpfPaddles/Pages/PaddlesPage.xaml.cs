using System.Windows;
using System.Windows.Controls;
using Pickleball.Shared.Data;

namespace WpfPaddles.Pages;

public partial class PaddlesPage : Page
{
    private readonly IDapperPaddleCatalog _paddleCatalog;

    public PaddlesPage(IDapperPaddleCatalog paddleCatalog)
    {
        InitializeComponent();
        _paddleCatalog = paddleCatalog;
        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        try
        {
            StatusText.Visibility = Visibility.Visible;
            StatusText.Text = "Loading paddles...";
            PaddleItems.ItemsSource = await _paddleCatalog.GetPaddlesAsync();
            StatusText.Visibility = Visibility.Collapsed;
        }
        catch (Exception ex)
        {
            StatusText.Visibility = Visibility.Visible;
            StatusText.Text = ex.Message;
            StatusText.Foreground = System.Windows.Media.Brushes.Firebrick;
        }
    }

    private void ViewDetails_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not int paddleId)
        {
            return;
        }

        NavigationService?.Navigate(new PaddleDetailPage(_paddleCatalog, paddleId));
    }
}
