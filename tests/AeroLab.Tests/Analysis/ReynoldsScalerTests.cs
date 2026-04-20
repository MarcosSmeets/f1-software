using AeroLab.Analysis.Reynolds;

namespace AeroLab.Tests.Analysis;

public class ReynoldsScalerTests
{
    [Fact]
    public void ScaleCd_ScalesLikeRePowMinusZeroPointTwo()
    {
        double cdRef = 1.2;
        double reRef = 5e6;
        double reTarget = 10e6;
        double scaled = ReynoldsScaler.ScaleCd(cdRef, reRef, reTarget);
        double expected = cdRef * Math.Pow(reTarget / reRef, -0.2);
        scaled.Should().BeApproximately(expected, expected * 1e-4);
    }

    [Fact]
    public void ScaleCl_IsInvariant()
    {
        ReynoldsScaler.ScaleCl(2.5, 5e6, 10e6).Should().Be(2.5);
    }
}
