# AeroLab

**F1 Aerodynamics Analysis Suite** — ferramentas de processamento e análise aero em C# .NET 8 + Avalonia UI (desktop multiplataforma).

![dotnet](https://img.shields.io/badge/.NET-8.0-blue)
![avalonia](https://img.shields.io/badge/Avalonia-11.2-8B5CF6)
![ci](https://img.shields.io/github/actions/workflow/status/placeholder-org/f1-software/ci.yml?branch=main&label=CI)
![codeql](https://img.shields.io/github/actions/workflow/status/placeholder-org/f1-software/codeql.yml?branch=main&label=CodeQL)
![license](https://img.shields.io/badge/license-MIT-green)

📚 **Documentação**: [Arquitetura](docs/ARCHITECTURE.md) · [Glossário de Domínio](docs/DOMAIN.md) · [Contribuir](CONTRIBUTING.md) · [Changelog](CHANGELOG.md)

## Módulos

| Módulo | Estado | Descrição |
|--------|--------|-----------|
| **Aero Map** | Ativo | Varrimento sintético tipo túnel (ride height × yaw), mapas CL/CD interpolados em grid com splines bicúbias por tensor nas fatias do sweep. |
| **Correlation** | Ativo | Correlação CFD↔túnel pareada, estatísticas de regressão em CL/CD, scatter e heatmap de divergência ΔCL. |
| **ATR Compliance** | Ativo | Sliding scale ilustrativa vs rank de construtor, ledger de uso WTT / CFD MAUh, gráfico acumulado vs caps, níveis de alerta 80 / 95 / 100%. |
| **Parts Evaluation** | Ativo | Teste t pareado sobre ΔCL em malha igual (baseline vs ganho sintético de CL). |
| **Flow 3D** | Ativo | Visualização ilustrativa: campo inviscid sintético + RK4 para linhas de corrente e silhueta do veículo (malha glTF CC0 em `Assets/Models/` + fallback wireframe; não substitui CFD nem malha real). |

Persistência opcional de runs em **Parquet** (`ParquetRunRepository`), sessões com manifesto JSON (`SessionStore`), export CSV (`CsvExporter`).

## Workspace na UI

- **Último run de túnel** (Aero Map) alimenta o estado partilhado (`WorkspaceState`): resumo na barra lateral, export e **Flow 3D** (opcional “Sync Aero Map workspace” para β / stall blend sugeridos).
- **Exportar pasta**: manifest `aerolab-export.json` + run em Parquet no directório escolhido.
- **Importar CSV**: formato compatível com `CsvExporter` (ver testes em `CsvRunImporterTests`).

CI executa um **gate de cobertura** (linha ≥80% em `AeroLab.Analysis` e `AeroLab.Compliance`) via `scripts/check_coverage_gate.py`.

Malha Flow (`f1_style_car.glb`): origem e licença em [src/AeroLab.App/Assets/Models/README.txt](src/AeroLab.App/Assets/Models/README.txt); guia em [docs/GLTF_ASSETS.md](docs/GLTF_ASSETS.md).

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
