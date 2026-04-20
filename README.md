# AeroLab

**F1 Aerodynamics Analysis Suite** — ferramentas de processamento e análise aero em C# .NET 8 + Avalonia UI (desktop multiplataforma).

![dotnet](https://img.shields.io/badge/.NET-8.0-blue)
![avalonia](https://img.shields.io/badge/Avalonia-11.2-8B5CF6)

## Módulos

| Módulo | Estado | Descrição |
|--------|--------|-----------|
| **Aero Map** | Ativo | Varrimento sintético tipo túnel (ride height × yaw), mapas CL/CD interpolados em grid com splines bicúbias por tensor nas fatias do sweep. |
| **Correlation** | Ativo | Correlação CFD↔túnel pareada, estatísticas de regressão em CL/CD, scatter e heatmap de divergência ΔCL. |
| **ATR Compliance** | Ativo | Sliding scale ilustrativa vs rank de construtor, ledger de uso WTT / CFD MAUh, gráfico acumulado vs caps, níveis de alerta 80 / 95 / 100%. |
| **Parts Evaluation** | Ativo | Teste t pareado sobre ΔCL em malha igual (baseline vs ganho sintético de CL). |
| **Flow 3D** | Ativo | Visualização ilustrativa: campo inviscid sintético + RK4 para linhas de corrente e silhueta wireframe (não substitui CFD nem malha real). |

Persistência opcional de runs em **Parquet** (`ParquetRunRepository`), sessões com manifesto JSON (`SessionStore`), export CSV (`CsvExporter`).

## Modelo físico (sintético)

Curva de downforce com solo e stall de porpoising + ruído específico de túnel vs CFD conforme especificação do projeto.

## Execução

```bash
dotnet restore AeroLab.sln
dotnet build AeroLab.sln
dotnet run --project src/AeroLab.App
dotnet test tests/AeroLab.Tests/AeroLab.Tests.csproj
```

> **Linux**: instale o SDK via pacotes da distro ou Microsoft (glibc ≥ 2.33) para a UI Avalonia/Skia funcionar fora do snap antigo.

## Solution

```
src/AeroLab.Core          # Domínio, correlação (DTOs), abstrações
src/AeroLab.Analysis      # Mapas, fitting (LOESS/TPS/bicúbico), Reynolds, correlação, fluxo sintético, Parts
src/AeroLab.Data          # Gerador sintético, Parquet/CSV/sessões
src/AeroLab.Compliance    # Regras ATR ilustrativas, ledger, relatório
src/AeroLab.App           # Avalonia — MVVM + ScottPlot + vista Flow 3D (Canvas)
tests/AeroLab.Tests       # xUnit + FluentAssertions
```

## Bibliotecas principais

MathNet.Numerics, ScottPlot.Avalonia, Parquet.Net, CsvHelper, CommunityToolkit.Mvvm.

Assets 3D: geometria placeholder em código (`CarWireframe`); pode substituir por modelo glTF licenciado ligando um loader à mesma pipeline de projeção.
