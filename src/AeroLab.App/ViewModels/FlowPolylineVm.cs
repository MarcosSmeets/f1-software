using Avalonia;
using Avalonia.Collections;
using Avalonia.Media;

namespace AeroLab.App.ViewModels;

public sealed class FlowPolylineVm
{
    public FlowPolylineVm(IEnumerable<Point> points, Color strokeColor, double strokeWidth = 1.2)
    {
        Points = new AvaloniaList<Point>();
        foreach (Point p in points)
        {
            Points.Add(p);
        }

        Stroke = new SolidColorBrush(strokeColor);
        StrokeThickness = strokeWidth;
    }

    public IAvaloniaList<Point> Points { get; }

    public IBrush Stroke { get; }

    public double StrokeThickness { get; }
}
