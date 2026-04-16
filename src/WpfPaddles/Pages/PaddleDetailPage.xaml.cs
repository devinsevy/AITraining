using System.Windows;
using System.Windows.Controls;
using Pickleball.Shared.Data;

namespace WpfPaddles.Pages;

public partial class PaddleDetailPage : Page
{
    private readonly IDapperPaddleCatalog _paddleCatalog;
    private readonly int _paddleId;

    public PaddleDetailPage(IDapperPaddleCatalog paddleCatalog, int paddleId)
    {
        InitializeComponent();
        _paddleCatalog = paddleCatalog;
        _paddleId = paddleId;
        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        try
        {
            StatusText.Visibility = Visibility.Visible;
            StatusText.Text = "Loading paddle details...";

            var detail = await _paddleCatalog.GetPaddleDetailAsync(_paddleId);
            if (detail is null)
            {
                StatusText.Text = "That paddle could not be found.";
                StatusText.Foreground = System.Windows.Media.Brushes.Firebrick;
                return;
            }

            DataContext = detail;
            StatusText.Visibility = Visibility.Collapsed;
            ContentGrid.Visibility = Visibility.Visible;
            ReviewsPanel.Visibility = Visibility.Visible;
        }
        catch (Exception ex)
        {
            StatusText.Text = ex.Message;
            StatusText.Foreground = System.Windows.Media.Brushes.Firebrick;
        }
    }

    private void Back_Click(object sender, RoutedEventArgs e)
    {
        if (NavigationService?.CanGoBack == true)
        {
            NavigationService.GoBack();
        }
    }
}
