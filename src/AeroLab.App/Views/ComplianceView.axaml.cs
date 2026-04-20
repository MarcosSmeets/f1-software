using AeroLab.App.ViewModels;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AeroLab.App.Views;

public partial class ComplianceView : UserControl
{
    public ComplianceView()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);

    private void OnDataContextChanged(object? sender, System.EventArgs e)
    {
        if (DataContext is ComplianceViewModel vm)
        {
            var plot = this.FindControl<ScottPlot.Avalonia.AvaPlot>("CompliancePlotControl");
            if (plot is not null)
            {
                vm.AttachPlot(plot);
            }
        }
    }
}
