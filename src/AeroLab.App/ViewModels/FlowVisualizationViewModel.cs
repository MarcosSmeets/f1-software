using System.Collections.ObjectModel;
using System.Threading.Tasks;
using AeroLab.Analysis.FlowSynth;
using AeroLab.App.Flow;
using AeroLab.App.Services;
using Avalonia;
using Avalonia.Media;
using Avalonia.Platform;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AeroLab.App.ViewModels;

public partial class FlowVisualizationViewModel : ViewModelBase
{
    private readonly WorkspaceState _workspace;

    [ObservableProperty] private double _yawDegrees = 3;

    [ObservableProperty] private double _stallBlend = 0.35;

    [ObservableProperty] private bool _syncFromWorkspace = true;

    [ObservableProperty]
    private string _statusText =
        "Campo sintético ilustrativo — não é CFD. Ajuste β e gere linhas de corrente.";

    [ObservableProperty] private bool _isBusy;

    public ObservableCollection<FlowPolylineVm> Polylines { get; } = [];

    public FlowVisualizationViewModel(WorkspaceState workspace)
    {
        _workspace = workspace;
    }

    [RelayCommand]
    private async Task GenerateAsync()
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

            double yaw = YawDegrees;
            double stall = StallBlend;

            // Load GLB edges via Avalonia asset loader (sync but fast); safe off UI thread.
            IReadOnlyList<(Vec3 A, Vec3 B)> carEdges = CarWireframe.EdgesMm();
            try
            {
                using Stream stream = AssetLoader.Open(new Uri(GltfCarGeometry.DefaultCarAssetUri));
                if (GltfCarGeometry.TryLoadEdges(stream, out IReadOnlyList<(Vec3 A, Vec3 B)> gltfEdges) &&
                    gltfEdges.Count > 0)
                {
                    carEdges = gltfEdges;
                }
            }
            catch
            {
                // Missing asset or invalid GLB — keep CarWireframe placeholder.
            }

            List<FlowPolylineVm> computed = await Task.Run(() => ComputePolylines(yaw, stall, carEdges));

            Polylines.Clear();
            foreach (FlowPolylineVm vm in computed)
            {
                Polylines.Add(vm);
            }

            StatusText =
                $"{Polylines.Count} linhas • β={YawDegrees:0.#}° • campo analítico ilustrativo";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private static List<FlowPolylineVm> ComputePolylines(
        double yawDegrees,
        double stallBlend,
        IReadOnlyList<(Vec3 A, Vec3 B)> carEdges)
    {
        var field = new SyntheticWindField(45, yawDegrees, stallBlend);

        double scale = 42;
        var center = new System.Numerics.Vector2(420, 280);
        var result = new List<FlowPolylineVm>(carEdges.Count + 64);

        foreach ((Vec3 a, Vec3 b) in carEdges)
        {
            Point pa = FlowProjector.Project(a, yawDegrees, 12, scale, center);
            Point pb = FlowProjector.Project(b, yawDegrees, 12, scale, center);
            result.Add(new FlowPolylineVm([pa, pb], Color.FromRgb(230, 230, 235), 1.8));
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
            {
                projected.Add(FlowProjector.Project(p, yawDegrees, 12, scale, center));
            }

            double speed = field.Velocity(seed).Length;
            byte heat = (byte)Math.Clamp(80 + speed * 3.5, 40, 255);
            var color = Color.FromRgb(heat, (byte)(heat / 2), (byte)Math.Clamp(255 - heat, 40, 255));
            result.Add(new FlowPolylineVm(projected, color, 1.15));
        }

        return result;
    }
}
