using System;
using System.IO;
using System.Threading.Tasks;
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
using Serilog;

namespace AeroLab.App;

public static class Program
{
    public static IServiceProvider Services { get; private set; } = null!;

    [STAThread]
    public static void Main(string[] args)
    {
        LoggingSetup.ConfigureGlobalLogger();
        AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;

        try
        {
            Log.Information("AeroLab starting (pid {Pid})", Environment.ProcessId);
            Services = BuildServices();
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "AeroLab terminated unexpectedly");
            throw;
        }
        finally
        {
            Log.Information("AeroLab shutting down");
            Log.CloseAndFlush();
        }
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();

    private static IServiceProvider BuildServices()
    {
        var services = new ServiceCollection();

        services.AddAeroLabLogging();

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

    private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception ex)
        {
            Log.Fatal(ex, "Unhandled exception (terminating={IsTerminating})", e.IsTerminating);
        }
        else
        {
            Log.Fatal("Unhandled non-exception error object: {Obj}", e.ExceptionObject);
        }
    }

    private static void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        Log.Error(e.Exception, "Unobserved task exception");
        e.SetObserved();
    }
}
