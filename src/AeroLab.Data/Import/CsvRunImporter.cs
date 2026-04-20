using System.Globalization;
using AeroLab.Core.Aerodynamics;
using AeroLab.Core.Units;

namespace AeroLab.Data.Import;

/// <summary>Minimal CSV loader for AeroLab exports (tunnel-style sweep points).</summary>
public static class CsvRunImporter
{
    /// <summary>
    /// Expected columns (header row): run_id, timestamp, source, configuration_id, scale_factor, test_speed_ms, reynolds,
    /// front_mm, rear_mm, yaw_deg, cl, cd, copx.
    /// </summary>
    public static Run ImportTunnelRun(StreamReader reader, string defaultConfigurationId = "imported")
    {
        string? headerLine = reader.ReadLine();
        if (headerLine is null)
        {
            throw new InvalidDataException("CSV is empty.");
        }

        string[] headers = SplitCsv(headerLine);
        int idx(string name)
        {
            for (int i = 0; i < headers.Length; i++)
            {
                if (string.Equals(headers[i].Trim(), name, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            return -1;
        }

        int iRun = idx("run_id");
        int iTs = idx("timestamp");
        int iSrc = idx("source");
        int iCfg = idx("configuration_id");
        int iScale = idx("scale_factor");
        int iSpeed = idx("test_speed_ms");
        int iRe = idx("reynolds");
        int iFh = idx("front_mm");
        int iRh = idx("rear_mm");
        int iYaw = idx("yaw_deg");
        int iCl = idx("cl");
        int iCd = idx("cd");
        int iCop = idx("copx");
        int iCopZ = idx("copz");

        if (iFh < 0 || iRh < 0 || iYaw < 0 || iCl < 0 || iCd < 0 || iCop < 0)
        {
            throw new InvalidDataException("CSV missing required columns (front_mm, rear_mm, yaw_deg, cl, cd, copx).");
        }

        Guid runId = Guid.NewGuid();
        DateTimeOffset ts = DateTimeOffset.UtcNow;
        RunSource src = RunSource.Tunnel;
        string cfg = defaultConfigurationId;
        double scale = 0.6;
        double speed = 50;
        double re = 1e6;

        var points = new List<AeroPoint>();
        while (!reader.EndOfStream)
        {
            string? line = reader.ReadLine();
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] cols = SplitCsv(line);
            string Cell(int i) => i >= 0 && i < cols.Length ? cols[i] : "";

            if (iRun >= 0 && Guid.TryParse(Cell(iRun), out Guid gid))
            {
                runId = gid;
            }

            if (iTs >= 0 && DateTimeOffset.TryParse(Cell(iTs), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTimeOffset dto))
            {
                ts = dto;
            }

            if (iSrc >= 0 && Enum.TryParse(Cell(iSrc), ignoreCase: true, out RunSource parsed))
            {
                src = parsed;
            }

            if (iCfg >= 0 && !string.IsNullOrWhiteSpace(Cell(iCfg)))
            {
                cfg = Cell(iCfg);
            }

            if (iScale >= 0 && double.TryParse(Cell(iScale), CultureInfo.InvariantCulture, out double sc))
            {
                scale = sc;
            }

            if (iSpeed >= 0 && double.TryParse(Cell(iSpeed), CultureInfo.InvariantCulture, out double sp))
            {
                speed = sp;
            }

            if (iRe >= 0 && double.TryParse(Cell(iRe), CultureInfo.InvariantCulture, out double rv))
            {
                re = rv;
            }

            double fh = double.Parse(Cell(iFh), CultureInfo.InvariantCulture);
            double rh = double.Parse(Cell(iRh), CultureInfo.InvariantCulture);
            double yaw = double.Parse(Cell(iYaw), CultureInfo.InvariantCulture);
            double cl = double.Parse(Cell(iCl), CultureInfo.InvariantCulture);
            double cd = double.Parse(Cell(iCd), CultureInfo.InvariantCulture);
            double cop = double.Parse(Cell(iCop), CultureInfo.InvariantCulture);
            double copz = iCopZ >= 0 && iCopZ < cols.Length && !string.IsNullOrWhiteSpace(Cell(iCopZ))
                ? double.Parse(Cell(iCopZ), CultureInfo.InvariantCulture)
                : 0;

            points.Add(new AeroPoint(
                new RideHeight(new Millimetres(fh), new Millimetres(rh)),
                new YawCondition(new Degrees(yaw)),
                new Coefficient(cl, cd, cop, copz)));
        }

        if (points.Count == 0)
        {
            throw new InvalidDataException("No data rows.");
        }

        var meta = new Dictionary<string, string>
        {
            ["import"] = "CsvRunImporter.v1",
        };

        return new Run(
            runId,
            src,
            ts,
            cfg,
            scale,
            new MetresPerSecond(speed),
            re,
            points,
            meta);
    }

    private static string[] SplitCsv(string line)
    {
        return line.Split(',');
    }
}
