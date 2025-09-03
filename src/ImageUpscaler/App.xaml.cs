using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Windows;
using ImageUpscaler.Core.Interfaces;
using ImageUpscaler.Core.Services;
using ImageUpscaler.ViewModels;
using ImageUpscaler.Views;

namespace ImageUpscaler;

public partial class App : Application
{
    private IHost? _host;

    protected override void OnStartup(StartupEventArgs e)
    {
        // Configurar servicios
        _host = Host.CreateDefaultBuilder()
            .ConfigureServices(ConfigureServices)
            .ConfigureLogging(logging =>
            {
                logging.ClearProviders();
                logging.AddConsole();
                logging.SetMinimumLevel(LogLevel.Information);
            })
            .Build();

        // Iniciar servicios
        _host.Start();

        // Mostrar ventana principal
        var mainWindow = _host.Services.GetRequiredService<MainWindow>();
        mainWindow.Show();

        base.OnStartup(e);
    }

    private void ConfigureServices(IServiceCollection services)
    {
        // Registrar HttpClient
        services.AddHttpClient<IModelManager, ModelManager>();

        // Registrar servicios principales
        services.AddSingleton<IImageProcessor, OpenCvImageProcessor>();
        services.AddSingleton<IModelManager, ModelManager>();
        services.AddSingleton<IImageUpscaler, OnnxImageUpscaler>();

        // Registrar ViewModels
        services.AddTransient<MainViewModel>();
        services.AddTransient<SettingsViewModel>();
        services.AddTransient<BatchProcessingViewModel>();

        // Registrar Views
        services.AddTransient<MainWindow>();
        // TODO: Implementar estas ventanas en futuras versiones
        // services.AddTransient<SettingsWindow>();
        // services.AddTransient<BatchProcessingWindow>();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _host?.Dispose();
        base.OnExit(e);
    }
}
