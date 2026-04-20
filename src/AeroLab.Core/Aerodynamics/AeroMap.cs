namespace AeroLab.Core.Aerodynamics;

public sealed record AeroMap(
    Guid SourceRunId,
    double[] FrontHeightAxis,
    double[] RearHeightAxis,
    double[] YawAxis,
    double[,,] CL,
    double[,,] CD,
    double[,,] CoPx,
    double[,,]? SigmaCL = null)
{
    public int FrontHeightCount => FrontHeightAxis.Length;
    public int RearHeightCount => RearHeightAxis.Length;
    public int YawCount => YawAxis.Length;

    public Coefficient Sample(int iFront, int iRear, int iYaw) =>
        new(CL[iFront, iRear, iYaw], CD[iFront, iRear, iYaw], CoPx[iFront, iRear, iYaw]);
}
