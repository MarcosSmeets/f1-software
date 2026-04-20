namespace AeroLab.Data.Persistence;

/// <summary>Flat row for Parquet serialization (one row per aero sample).</summary>
public sealed class RunParquetRecord
{
    public string RunId { get; set; } = "";

    public string Timestamp { get; set; } = "";

    public string Source { get; set; } = "";

    public string ConfigurationId { get; set; } = "";

    public double ScaleFactor { get; set; }

    public double TestSpeedMs { get; set; }

    public double Reynolds { get; set; }

    public double FrontMm { get; set; }

    public double RearMm { get; set; }

    public double YawDeg { get; set; }

    public double CL { get; set; }

    public double CD { get; set; }

    public double CoPx { get; set; }

    public double CoPz { get; set; }

    public double? SigmaCL { get; set; }

    public double? SigmaCD { get; set; }

    public double? SigmaCoPx { get; set; }
}
