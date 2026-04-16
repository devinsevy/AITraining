using System.Windows;
using Pickleball.Shared.Data;

namespace WpfPaddles;

public partial class App : Application
{
    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            await AppDatabase.EnsureCreatedAndSeededAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Startup error", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown();
        }
    }
}
