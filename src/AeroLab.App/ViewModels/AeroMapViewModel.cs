using System.Threading.Tasks;
using AeroLab.App.Services;
using AeroLab.Core.Abstractions;
using AeroLab.Core.Aerodynamics;
using AeroLab.Data.Synthetic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ScottPlot;
using ScottPlot.Avalonia;

namespace AeroLab.App.ViewModels;

public partial class AeroMapViewModel : ViewModelBase
{
    private readonly SyntheticRunGenerator _generator;
    private readonly IAeroMapBuilder _mapBuilder;
    private readonly WorkspaceState _workspace;

    private AvaPlot? _clControl;
    private AvaPlot? _cdControl;
    private AeroMap? _lastMap;

    [ObservableProperty] private string _statusText = "Pronto. Clique em Gerar pra simular um varrimento de túnel.";
    [ObservableProperty] private int _seed = 42;
    [ObservableProperty] private int _yawSteps = 3;
    [ObservableProperty] private int _frontSteps = 11;
    [ObservableProperty] private int _rearSteps = 11;
    [ObservableProperty] private int _yawSliceIndex;
    [ObservableProperty] private double _peakCl;
    [ObservableProperty] private double _peakEfficiency;
    [ObservableProperty] private bool _isBusy;

    public AeroMapViewModel(SyntheticRunGenerator generator, IAeroMapBuilder mapBuilder, WorkspaceState workspace)
    {
        _generator = generator;
        _mapBuilder = mapBuilder;
        _workspace = workspace;
    }

    public void AttachPlots(AvaPlot cl, AvaPlot cd)
    {
        _clControl = cl;
        _cdControl = cd;
        InitialisePlot(cl.Plot, "CL (downforce)");
        InitialisePlot(cd.Plot, "CD (drag)");
        cl.Refresh();
        cd.Refresh();
    }

    partial void OnYawSliceIndexChanged(int value)
    {
        if (_lastMap is not null)
            Render(_lastMap);
    }

    [RelayCommand]
    private async Task GenerateAsync()
    {
        if (_clControl is null || _cdControl is null)
        {
            return;
        }

        IsBusy = true;
        StatusText = "Gerando varrimento de túnel...";
        try
        {
            var plan = new SweepPlan(
                FrontMin: new(15), FrontMax: new(35), FrontSteps: FrontSteps,
                RearMin: new(35), RearMax: new(75), RearSteps: RearSteps,
                YawMin: new(0), YawMax: new(6), YawSteps: YawSteps,
                TestSpeed: new(50), ScaleFactor: 0.6);

            var run = await Task.Run(() => _generator.Generate(plan, RunSource.Tunnel, Seed));
            var map = await Task.Run(() => _mapBuilder.Build(run, 81, 81));

            _lastMap = map;
            Render(map);

            PeakCl = Max3D(map.CL);
            PeakEfficiency = MaxEfficiency(map);
            _workspace.SetFromAeroMap(run, plan, PeakCl, Seed);
            int slice = System.Math.Clamp(YawSliceIndex, 0, map.YawAxis.Length - 1);
            StatusText = $"{run.PointCount} pontos • Re={run.Reynolds:0.#e+0} • slice β={map.YawAxis[slice]:0.0}°";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void Render(AeroMap map)
    {
        if (_clControl is null || _cdControl is null)
        {
            return;
        }

        int slice = System.Math.Clamp(YawSliceIndex, 0, map.YawAxis.Length - 1);

        ApplyHeatmap(_clControl, map, slice, useMagma: false, label: "CL");
        ApplyHeatmap(_cdControl, map, slice, useMagma: true, label: "CD");
    }

    private static void ApplyHeatmap(AvaPlot control, AeroMap map, int slice, bool useMagma, string label)
    {
        var plot = control.Plot;
        plot.Clear();

        double[,] grid = Slice(useMagma ? map.CD : map.CL, slice);

        var hm = plot.Add.Heatmap(grid);
        hm.Extent = new CoordinateRect(
            map.FrontHeightAxis[0], map.FrontHeightAxis[^1],
            map.RearHeightAxis[0], map.RearHeightAxis[^1]);
        hm.Colormap = useMagma ? new ScottPlot.Colormaps.Magma() : new ScottPlot.Colormaps.Viridis();
        plot.Add.ColorBar(hm);

        plot.Title($"{label} • β={map.YawAxis[slice]:0.0}°");
        plot.XLabel("Front ride height [mm]");
        plot.YLabel("Rear ride height [mm]");
        plot.Axes.AutoScale();
        control.Refresh();
    }

    private static void InitialisePlot(Plot plot, string title)
    {
        plot.Title(title);
        plot.XLabel("Front ride height [mm]");
        plot.YLabel("Rear ride height [mm]");
    }

    private static double[,] Slice(double[,,] cube, int k)
    {
        int n = cube.GetLength(0);
        int m = cube.GetLength(1);
        var grid = new double[m, n];
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                grid[j, i] = cube[i, j, k];
            }
        }

        return grid;
    }

    private static double Max3D(double[,,] cube)
    {
        double max = double.MinValue;
        foreach (var v in cube)
        {
            if (v > max)
            {
                max = v;
            }
        }

        return max;
    }

    private static double MaxEfficiency(AeroMap map)
    {
        double best = 0;
        for (int i = 0; i < map.FrontHeightCount; i++)
        {
            for (int j = 0; j < map.RearHeightCount; j++)
            {
                for (int k = 0; k < map.YawCount; k++)
                {
                    double cd = map.CD[i, j, k];
                    if (cd > 0)
                    {
                        double ld = map.CL[i, j, k] / cd;
                        if (ld > best)
                        {
                            best = ld;
                        }
                    }
                }
            }
        }

        return best;
    }
}
