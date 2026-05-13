using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using TaskManagerWPF.Services;
using TaskManagerWPF.ViewModels;

namespace TaskManagerWPF;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        try
        {
            base.OnStartup(e);

            var services = new ServiceCollection();
            services.AddSingleton<IDataService, JsonDataService>();
            services.AddTransient<MainViewModel>();

            var provider = services.BuildServiceProvider();
            
            var mainWindow = new MainWindow();
            mainWindow.DataContext = provider.GetRequiredService<MainViewModel>();
            mainWindow.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Ошибка при запуске приложения:\n\n{ex.Message}\n\n{ex.InnerException?.Message}",
                "Ошибка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            
            throw;
        }
    }
}