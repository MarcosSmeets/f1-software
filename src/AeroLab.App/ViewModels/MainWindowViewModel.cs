using System.Threading.Tasks;
using AeroLab.App.Services;
using AeroLab.Core.Aerodynamics;
using AeroLab.Data.Import;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AeroLab.App.ViewModels;

public sealed partial class MainWindowViewModel : ViewModelBase
{
    private readonly WorkspaceExportService _exportService;

    public ShellViewModel Shell { get; }

    public MainWindowViewModel(ShellViewModel shell, WorkspaceState workspace, WorkspaceExportService exportService)
    {
        Shell = shell;
        Workspace = workspace;
        _exportService = exportService;
        WorkspaceSummary = workspace.SummaryLine;
        workspace.Changed += (_, _) => WorkspaceSummary = workspace.SummaryLine;
    }

    public WorkspaceState Workspace { get; }

    [ObservableProperty] private string _workspaceSummary = "";

    [RelayCommand]
    private async Task ExportWorkspaceFolderAsync()
    {
        Avalonia.Platform.Storage.IStorageFolder? picked = await AppFileDialogs.PickFolderAsync("Exportar pasta AeroLab");
        if (picked is null)
        {
            return;
        }

        string? dest = AppFileDialogs.TryLocalPath(picked);
        if (string.IsNullOrEmpty(dest))
        {
            return;
        }

        await _exportService.ExportWorkspaceFolderAsync(dest, Workspace);
        WorkspaceSummary = $"Export guardado em: {dest}";
    }

    [RelayCommand]
    private async Task ImportCsvRunAsync()
    {
        Avalonia.Platform.Storage.IStorageFile? file = await AppFileDialogs.PickCsvAsync("Importar CSV de corrida");
        if (file is null)
        {
            return;
        }

        await using Stream stream = await file.OpenReadAsync();
        using var reader = new StreamReader(stream);
        Run run = CsvRunImporter.ImportTunnelRun(reader);
        Workspace.SetImportedTunnelRun(run);
        WorkspaceSummary = Workspace.SummaryLine + " (CSV)";
    }
}
