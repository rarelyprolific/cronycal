using Avalonia;
using Avalonia.Controls;
using Avalonia.Themes.Fluent;
using Cronycal.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cronycal.UI;

internal static class Program
{
    public static void Main(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables()
            .Build();

        var services = new ServiceCollection();

        ConfigureServices(services, configuration);

        using var serviceProvider = services.BuildServiceProvider();

        App.Services = serviceProvider;

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        // Register windows
        services.AddTransient<MainWindow>();

        // Register application services
        services.AddCronycalDataDependencies(configuration);
    }

    public static AppBuilder BuildAvaloniaApp()
    {
        return AppBuilder.Configure<App>().UsePlatformDetect();
    }
}
