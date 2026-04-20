# AeroLab

**F1 Aerodynamics Analysis Suite** — ferramentas de processamento e análise aero no estilo das equipes de Fórmula 1, em C# .NET 8 + Avalonia UI.

![phase](https://img.shields.io/badge/phase-1-FFB000)
![dotnet](https://img.shields.io/badge/.NET-8.0-blue)
![avalonia](https://img.shields.io/badge/Avalonia-11.2-8B5CF6)

## Módulos

| Módulo | Status | O que faz |
|---|---|---|
| **Aero Map** | ✅ Fase 1 | Gera varrimentos sintéticos de túnel (ride height × yaw), reconstrói polares de CL/CD/CoP em grid 2D. |
| **CFD↔Tunnel Correlation** | 🔜 Fase 3 | Pareamento CFD vs túnel, R²/RMSE/bias, heatmap de divergência. |
| **ATR Compliance** | 🔜 Fase 4 | Rastreamento do sliding-scale da FIA (WTT + CFD MAUh), burn-down, alertas. |
| **Parts Evaluation** | 🔜 Fase 5 | A/B paired Welch t-test entre configurações, Δ com incerteza. |

## Modelo físico (gerador sintético)

Curva de downforce com efeito solo + stall de porpoising:

```
CL = CL_max · (1 − exp(−k₁/h_eff)) − CL_stall · σ((h_stall − h_eff)/w)
CD = CD₀ + k_ind · CL² + k_h · (1/h_eff − 1)
```

Sensibilidade a yaw, viés sistemático CFD (`CL_cfd = 1.03·CL − 0.04`) e ruído de balance Student-t com outliers 0.2%.

## Rodando

```bash
dotnet restore AeroLab.sln
dotnet build AeroLab.sln
dotnet run --project src/AeroLab.App
dotnet test
```

> ⚠️ **Aviso Linux**: o pacote `dotnet-sdk` via snap roda dentro de `core20` (glibc 2.31) e conflita com SkiaSharp (usado pelo Avalonia) que requer glibc ≥ 2.33. Instale o .NET 8 via `apt install dotnet-sdk-8.0` ou do Microsoft repo pra rodar a UI localmente. Build + testes funcionam normalmente no snap.

## Solution

```
src/AeroLab.Core        # Domínio puro (records imutáveis, unidades tipadas)
src/AeroLab.Analysis    # Fitting, estatística, Reynolds scaler
src/AeroLab.Data        # Gerador sintético + persistência
src/AeroLab.Compliance  # Rules engine da FIA ATR
src/AeroLab.App         # Avalonia UI
tests/AeroLab.Tests     # xUnit
```

## Libs principais

- **MathNet.Numerics** — numérica/estatística
- **ScottPlot.Avalonia** — heatmaps e plots
- **CommunityToolkit.Mvvm** — MVVM source-gen
- **Microsoft.Extensions.Hosting / DI** — composição
- **Parquet.Net** — persistência colunar (Fase 2+)
