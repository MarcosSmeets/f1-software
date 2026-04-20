using System;
using AeroLab.App.Services;
using AeroLab.App.ViewModels;
using AeroLab.App.Views;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace AeroLab.App;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        Dispatcher.UIThread.UnhandledException += OnDispatcherUnhandledException;

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var vm = Program.Services.GetRequiredService<MainWindowViewModel>();
            desktop.MainWindow = new MainWindow { DataContext = vm };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void OnDispatcherUnhandledException(object? sender, DispatcherUnhandledExceptionEventArgs e)
    {
        Log.Error(e.Exception, "Unhandled UI dispatcher exception");
        e.Handled = true;

        var message =
            $"Um erro inesperado ocorreu e foi registrado em:\n{LoggingSetup.LogDirectory}\n\n" +
            $"Detalhes: {e.Exception.GetType().Name}: {e.Exception.Message}";

        try
        {
            var dialog = new Window
            {
                Title = "AeroLab — Erro",
                Width = 520,
                Height = 220,
                SizeToContent = SizeToContent.Height,
                CanResize = false,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Content = new TextBlock
                {
                    Margin = new Thickness(20),
                    TextWrapping = Avalonia.Media.TextWrapping.Wrap,
                    Text = message,
                },
            };

            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop
                && desktop.MainWindow is { } owner)
            {
                dialog.ShowDialog(owner);
            }
            else
            {
                dialog.Show();
            }
        }
        catch (Exception dialogEx)
        {
            Log.Error(dialogEx, "Failed to display error dialog");
        }
    }
}
