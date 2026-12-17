using System.Windows;
using BarryAssistant.Application.Abstractions;
using BarryAssistant.Application.DependencyInjection;
using BarryAssistant.Infrastructure.DependencyInjection;
using BarryAssistant.Infrastructure.Settings;
using BarryAssistant.Wpf.Services;
using BarryAssistant.Wpf.ViewModels;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BarryAssistant.Wpf;

/// <summary>Composition root: builds configuration and the DI container, then shows the main window.</summary>
public partial class App : System.Windows.Application
{
    private ServiceProvider? _services;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            var configuration = BuildConfiguration();

            var errors = ConfigurationValidator.Validate(configuration);
            if (errors.Count > 0)
            {
                MessageBox.Show(
                    string.Join(Environment.NewLine + Environment.NewLine, errors),
                    "Configuration required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                Shutdown(1);
                return;
            }

            _services = BuildServices(configuration);

            // Fail fast if the conversation script is missing or invalid.
            _ = _services.GetRequiredService<IScenarioRepository>().Scenario;

            var window = _services.GetRequiredService<Views.MainWindow>();
            MainWindow = window;
            window.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Barry could not start", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _services?.Dispose();
        base.OnExit(e);
    }

    // Later sources override earlier ones: baseline -> local file -> user secrets -> environment.
    private static IConfiguration BuildConfiguration() =>
        new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: false)
            .AddUserSecrets<App>(optional: true)
            .AddEnvironmentVariables(prefix: "BARRY_")
            .Build();

    private static ServiceProvider BuildServices(IConfiguration configuration)
    {
        var services = new ServiceCollection();

        services.AddLogging(builder => builder.AddDebug().SetMinimumLevel(LogLevel.Debug));
        services.AddBarryApplication();
        services.AddBarryInfrastructure(configuration);

        services.AddSingleton<IUiDispatcher, WpfUiDispatcher>();
        services.AddSingleton<IDialogService, MessageBoxDialogService>();
        services.AddTransient<MainViewModel>();
        services.AddTransient<Views.MainWindow>();

        return services.BuildServiceProvider();
    }
}
