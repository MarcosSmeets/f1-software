using AeroLab.App.ViewModels;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AeroLab.App.Views;

public partial class AeroMapView : UserControl
{
    public AeroMapView()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void OnDataContextChanged(object? sender, System.EventArgs e)
    {
        if (DataContext is AeroMapViewModel vm)
        {
            var cl = this.FindControl<ScottPlot.Avalonia.AvaPlot>("ClPlotControl");
            var cd = this.FindControl<ScottPlot.Avalonia.AvaPlot>("CdPlotControl");
            if (cl is not null && cd is not null)
            {
                vm.AttachPlots(cl, cd);
            }
        }
    }
}
