using AeroLab.App.ViewModels;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AeroLab.App.Views;

public partial class PartsView : UserControl
{
    public PartsView()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);

    private void OnDataContextChanged(object? sender, System.EventArgs e)
    {
        if (DataContext is PartsViewModel vm)
        {
            var cl = this.FindControl<ScottPlot.Avalonia.AvaPlot>("ClBreakPlotControl");
            var cd = this.FindControl<ScottPlot.Avalonia.AvaPlot>("CdBreakPlotControl");
            if (cl is not null && cd is not null)
            {
                vm.AttachBreakdownPlots(cl, cd);
            }
        }
    }
}
