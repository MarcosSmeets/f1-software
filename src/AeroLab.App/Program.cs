using System;
using System.IO;
using AeroLab.Analysis.AeroMaps;
using AeroLab.Analysis.Correlation;
using AeroLab.Analysis.Parts;
using AeroLab.App.Services;
using AeroLab.App.ViewModels;
using AeroLab.Compliance.Ledger;
using AeroLab.Core.Abstractions;
using AeroLab.Data.Persistence;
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
        services.AddSingleton<ICorrelationEngine, CorrelationEngine>();
        services.AddSingleton<SyntheticRunGenerator>();
        services.AddSingleton<ComplianceLedger>();
        services.AddSingleton<PartEvaluator>();
        services.AddSingleton<WorkspaceState>();
        services.AddSingleton<WorkspaceExportService>();

        string runsDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AeroLab",
            "runs");
        Directory.CreateDirectory(runsDir);
        services.AddSingleton<IRunRepository>(_ => new ParquetRunRepository(runsDir));

        services.AddTransient<AeroMapViewModel>();
        services.AddTransient<CorrelationViewModel>();
        services.AddTransient<ComplianceViewModel>();
        services.AddTransient<PartsViewModel>();
        services.AddTransient<FlowVisualizationViewModel>();
        services.AddTransient<ShellViewModel>();
        services.AddTransient<MainWindowViewModel>();

        return services.BuildServiceProvider();
    }
}
