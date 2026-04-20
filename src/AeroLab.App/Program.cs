using System;
using AeroLab.Analysis.AeroMaps;
using AeroLab.App.ViewModels;
using AeroLab.Core.Abstractions;
using AeroLab.Data.Synthetic;
using Avalonia;
using Microsoft.Extensions.DependencyInjection;

namespace AeroLab.App;

public static class Program
{
    public static IServiceProvider Services { get; private set; } = null!;

    [STAThread]
    public static void Main(string[] args)
    {
        Services = BuildServices();
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();

    private static IServiceProvider BuildServices()
    {
        var services = new ServiceCollection();

        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<IAeroMapBuilder, AeroMapBuilder>();
        services.AddSingleton<SyntheticRunGenerator>();

        services.AddTransient<AeroMapViewModel>();
        services.AddTransient<CorrelationViewModel>();
        services.AddTransient<ComplianceViewModel>();
        services.AddTransient<PartsViewModel>();
        services.AddTransient<ShellViewModel>();
        services.AddTransient<MainWindowViewModel>();

        return services.BuildServiceProvider();
    }
}
