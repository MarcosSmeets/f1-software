using AeroLab.Core.Aerodynamics;
using MathNet.Numerics.Distributions;

namespace AeroLab.Data.Synthetic;

public sealed class NoiseInjector
{
    private readonly Random _rng;
    private readonly NoiseSpec _spec;

    public NoiseInjector(Random rng, NoiseSpec spec)
    {
        _rng = rng;
        _spec = spec;
    }

    public Coefficient Apply(Coefficient truth)
    {
        double sigmaCl = _spec.SigmaClIntercept + _spec.SigmaClSlope * Math.Abs(truth.CL);
        double sigmaCd = _spec.SigmaCdIntercept + _spec.SigmaCdSlope * Math.Abs(truth.CD);

        double noiseCl = SampleNoise(sigmaCl);
        double noiseCd = SampleNoise(sigmaCd);
        double noiseCop = Normal.Sample(_rng, 0, _spec.SigmaCoPx);

        double biasedCl = _spec.BiasClSlope * truth.CL + _spec.BiasClIntercept;
        double biasedCd = _spec.BiasCdSlope * truth.CD + _spec.BiasCdIntercept;

        return new Coefficient(biasedCl + noiseCl, biasedCd + noiseCd, truth.CoPx + noiseCop);
    }

    public Coefficient SigmaEstimate(Coefficient truth)
    {
        double sigmaCl = _spec.SigmaClIntercept + _spec.SigmaClSlope * Math.Abs(truth.CL);
        double sigmaCd = _spec.SigmaCdIntercept + _spec.SigmaCdSlope * Math.Abs(truth.CD);
        return new Coefficient(sigmaCl, sigmaCd, _spec.SigmaCoPx);
    }

    private double SampleNoise(double sigma)
    {
        if (_rng.NextDouble() < _spec.OutlierRate)
        {
            var t = StudentT.Sample(_rng, 0, sigma, _spec.OutlierDegreesOfFreedom);
            return t * 3.0;
        }
        return Normal.Sample(_rng, 0, sigma);
    }
}

public sealed record NoiseSpec(
    double SigmaClIntercept,
    double SigmaClSlope,
    double SigmaCdIntercept,
    double SigmaCdSlope,
    double SigmaCoPx,
    double OutlierRate,
    double OutlierDegreesOfFreedom,
    double BiasClSlope,
    double BiasClIntercept,
    double BiasCdSlope,
    double BiasCdIntercept)
{
    public static NoiseSpec Tunnel() => new(
        SigmaClIntercept: 0.005, SigmaClSlope: 0.005,
        SigmaCdIntercept: 0.003, SigmaCdSlope: 0.005,
        SigmaCoPx: 0.002,
        OutlierRate: 0.002, OutlierDegreesOfFreedom: 4,
        BiasClSlope: 1.0, BiasClIntercept: 0.0,
        BiasCdSlope: 1.0, BiasCdIntercept: 0.0);

    public static NoiseSpec Cfd() => new(
        SigmaClIntercept: 0.0015, SigmaClSlope: 0.001,
        SigmaCdIntercept: 0.001, SigmaCdSlope: 0.001,
        SigmaCoPx: 0.0008,
        OutlierRate: 0.0, OutlierDegreesOfFreedom: 0,
        BiasClSlope: 1.03, BiasClIntercept: -0.04,
        BiasCdSlope: 0.97, BiasCdIntercept: 0.0);
}
