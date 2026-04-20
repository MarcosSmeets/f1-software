using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AeroLab.App.ViewModels;

public partial class ShellViewModel : ViewModelBase
{
    private readonly AeroMapViewModel _aeroMap;
    private readonly CorrelationViewModel _correlation;
    private readonly ComplianceViewModel _compliance;
    private readonly PartsViewModel _parts;
    private readonly FlowVisualizationViewModel _flow;

    [ObservableProperty] private ViewModelBase _current;
    [ObservableProperty] private string _activeModule = "Aero Map";

    public ShellViewModel(
        AeroMapViewModel aeroMap,
        CorrelationViewModel correlation,
        ComplianceViewModel compliance,
        PartsViewModel parts,
        FlowVisualizationViewModel flow)
    {
        _aeroMap = aeroMap;
        _correlation = correlation;
        _compliance = compliance;
        _parts = parts;
        _flow = flow;
        _current = aeroMap;
    }

    [RelayCommand]
    private void ShowAeroMap()
    {
        Current = _aeroMap;
        ActiveModule = "Aero Map";
    }

    [RelayCommand]
    private void ShowCorrelation()
    {
        Current = _correlation;
        ActiveModule = "Correlation";
    }

    [RelayCommand]
    private void ShowCompliance()
    {
        Current = _compliance;
        ActiveModule = "ATR Compliance";
    }

    [RelayCommand]
    private void ShowParts()
    {
        Current = _parts;
        ActiveModule = "Parts Evaluation";
    }

    [RelayCommand]
    private void ShowFlowVisualization()
    {
        Current = _flow;
        ActiveModule = "Flow 3D";
    }
}
