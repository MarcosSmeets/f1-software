using System.Collections.ObjectModel;
using AeroLab.Analysis.FlowSynth;
using AeroLab.App.Flow;
using AeroLab.App.Services;
using Avalonia;
using Avalonia.Platform;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AeroLab.App.ViewModels;

public partial class FlowVisualizationViewModel : ViewModelBase
{
    private readonly WorkspaceState _workspace;

    [ObservableProperty] private double _yawDegrees = 3;

    [ObservableProperty] private double _stallBlend = 0.35;

    [ObservableProperty] private bool _syncFromWorkspace = true;

    [ObservableProperty] private string _statusText =
        "Campo sintético ilustrativo — não é CFD. Ajuste β e gere linhas de corrente.";

    [ObservableProperty] private bool _isBusy;

    public ObservableCollection<FlowPolylineVm> Polylines { get; } = [];

    public FlowVisualizationViewModel(WorkspaceState workspace)
    {
        _workspace = workspace;
    }

    [RelayCommand]
    private Task GenerateAsync()
    {
        IsBusy = true;
        try
        {
            if (SyncFromWorkspace)
            {
                (double y, double st) = _workspace.GetSuggestedFlowParameters();
                YawDegrees = y;
                StallBlend = st;
            }

            Polylines.Clear();
            var field = new SyntheticWindField(45, YawDegrees, StallBlend);

            double scale = 42;
            var center = new System.Numerics.Vector2(420, 280);

            IReadOnlyList<(Vec3 A, Vec3 B)> carEdges = CarWireframe.EdgesMm();
            try
            {
                using Stream stream = AssetLoader.Open(new Uri(GltfCarGeometry.DefaultCarAssetUri));
                if (GltfCarGeometry.TryLoadEdges(stream, out IReadOnlyList<(Vec3 A, Vec3 B)> gltfEdges) &&
                    gltfEdges.Count > 0)
                    carEdges = gltfEdges;
            }
            catch
            {
                // Missing asset or invalid GLB — keep CarWireframe placeholder.
            }

            foreach ((Vec3 a, Vec3 b) in carEdges)
            {
                Point pa = FlowProjector.Project(a, YawDegrees, 12, scale, center);
                Point pb = FlowProjector.Project(b, YawDegrees, 12, scale, center);
                Polylines.Add(new FlowPolylineVm([pa, pb], Color.FromRgb(230, 230, 235), 1.8));
            }

            var seeds = StreamlineTracer.SeedPlane(
                yMin: -1.0, yMax: 1.0, ny: 8,
                xStart: -12.0,
                zMin: 0.15, zMax: 2.2, nz: 6);

            foreach (Vec3 seed in seeds)
            {
                IReadOnlyList<Vec3> line = StreamlineTracer.TraceForward(
                    field, seed, stepSize: 0.18, maxSteps: 220,
                    stopInside: p => p.X is > -18 and < 14 && p.Z is > -0.5 and < 5);

                var projected = new List<Point>();
                foreach (Vec3 p in line)
                    projected.Add(FlowProjector.Project(p, YawDegrees, 12, scale, center));

                double speed = field.Velocity(seed).Length;
                byte heat = (byte)Math.Clamp(80 + speed * 3.5, 40, 255);
                var color = Color.FromRgb(heat, (byte)(heat / 2), (byte)Math.Clamp(255 - heat, 40, 255));
                Polylines.Add(new FlowPolylineVm(projected, color, 1.15));
            }

            StatusText =
                $"{Polylines.Count} linhas • β={YawDegrees:0.#}° • campo analítico ilustrativo";
        }
        finally
        {
            IsBusy = false;
        }

        return Task.CompletedTask;
    }
}
