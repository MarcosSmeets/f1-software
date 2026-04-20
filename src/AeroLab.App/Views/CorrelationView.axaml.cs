using AeroLab.App.ViewModels;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AeroLab.App.Views;

public partial class CorrelationView : UserControl
{
    public CorrelationView()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);

    private void OnDataContextChanged(object? sender, System.EventArgs e)
    {
        if (DataContext is CorrelationViewModel vm)
        {
            var scatter = this.FindControl<ScottPlot.Avalonia.AvaPlot>("ScatterPlotControl");
            var heatmap = this.FindControl<ScottPlot.Avalonia.AvaPlot>("HeatmapPlotControl");
            if (scatter is not null && heatmap is not null)
            {
                vm.AttachPlots(scatter, heatmap);
            }
        }
    }
}
