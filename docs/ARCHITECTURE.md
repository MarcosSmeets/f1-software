# Arquitetura do AeroLab

## Visão geral

AeroLab é uma aplicação desktop Avalonia (.NET 8, MVVM) dividida em camadas claras. O fluxo é: **Data** gera/carrega runs → **Analysis** processa (fitting, correlação, RK4) → **Compliance** audita → **App** renderiza via ScottPlot + Canvas.

```
┌─────────────────────────────────────────────────────────────┐
│                       AeroLab.App                           │
│  (Avalonia MVVM + ScottPlot + Flow 3D Canvas + DI host)     │
└────────────┬────────────┬────────────┬──────────────────────┘
             │            │            │
  ┌──────────▼──┐ ┌───────▼─────┐ ┌────▼──────────┐
  │ AeroLab     │ │ AeroLab     │ │ AeroLab       │
  │ .Analysis   │ │ .Compliance │ │ .Data         │
  │             │ │             │ │               │
  │ • AeroMaps  │ │ • ATR rules │ │ • Synthetic   │
  │ • Fitting   │ │ • Ledger    │ │ • Parquet     │
  │ • Streamln  │ │ • Reports   │ │ • CSV         │
  │ • Parts     │ │             │ │ • Sessions    │
  └───────┬─────┘ └──────┬──────┘ └──────┬────────┘
          │              │               │
          └──────────────▼───────────────┘
                   AeroLab.Core
           (records, DTOs, abstractions)
```

## Camadas

### AeroLab.Core
Domínio puro. Records imutáveis (`RunPoint`, `TunnelRun`, `CorrelationPair`), abstrações (`IClock`, `IRunRepository`, `IAeroMapBuilder`, `ICorrelationEngine`). Sem dependências externas.

### AeroLab.Analysis
Algoritmos numéricos:
- **AeroMaps/**: `AeroMapBuilder` constrói grid ride-height × yaw; `BicubicTensorSpline` interpola fatias.
- **Fitting/**: LOESS, Thin Plate Spline, Bicubic — plugáveis via `IFittingMethod`.
- **Flow/**: `StreamlineTracer` integra campos inviscid via RK4.
- **Correlation/**: regressão linear paired, R², RMSE, divergência heatmap.
- **Parts/**: paired t-test sobre ΔCL.
- **Reynolds/**: scaling turbulent (lei de potência).

### AeroLab.Data
Persistência + geradores:
- `SyntheticRunGenerator`: curva de downforce com solo + stall porpoising + ruído túnel/CFD.
- `ParquetRunRepository` (Parquet.Net): colunar, portátil.
- `CsvExporter`/`CsvRunImporter` (CsvHelper): interop.
- `SessionStore`: manifesto JSON do workspace.

### AeroLab.Compliance
Regras ATR (ilustrativas, não oficiais): caps sliding scale por rank, ledger de uso WTT/CFD MAUh, accrual reporting, alertas 80/95/100%.

### AeroLab.App
MVVM via CommunityToolkit.Mvvm, DI por `Microsoft.Extensions.DependencyInjection`, ScottPlot para 2D, Canvas Avalonia para Flow 3D (projeção perspectiva manual + glTF loader via SharpGLTF). Logging via Serilog.

## Fluxo de dados (exemplo: Aero Map → Flow)

1. `SyntheticRunGenerator` gera `TunnelRun` com N pontos.
2. `AeroMapViewModel` chama `IAeroMapBuilder.Build(run)` → grid CL/CD interpolado.
3. Usuário clica **"Use as workspace"** → `WorkspaceState` guarda run + grid.
4. `FlowVisualizationViewModel` lê `WorkspaceState`, deriva β/stall blend, chama `StreamlineTracer.Trace(field, seeds)` → projeta 3D→2D no Canvas.
5. `WorkspaceExportService` serializa sessão (JSON + Parquet) para pasta.

## Decisões-chave

- **Central Package Management**: versões em `Directory.Packages.props`, `<PackageReference>` sem versão — pin transitivo.
- **Records imutáveis** para DTOs → facilita testes e elimina mutação acidental.
- **DI explícita** no `Program.cs` (sem auto-discovery) para clareza.
- **`TreatWarningsAsErrors=true`** + `AnalysisMode=Recommended` → qualidade baseline no build.
- **Cobertura gate** no CI (script Python parseia Cobertura XML).
- **Flow 3D via Canvas**, não OpenGL/Vulkan: fidelidade ilustrativa, zero dependência nativa extra.

## Observabilidade

Serilog → Console + File sink rotativo (14 dias) em:
- Linux/macOS: `~/.local/share/AeroLab/logs/aerolab-YYYYMMDD.log`
- Windows: `%LOCALAPPDATA%\AeroLab\logs\aerolab-YYYYMMDD.log`

Todos os caminhos de erro passam por Serilog; crashes não tratados são capturados em 3 níveis (AppDomain, TaskScheduler, Avalonia Dispatcher).

## Testes

`xUnit + FluentAssertions + coverlet`. Fixtures em `tests/AeroLab.Tests/TestData/`. Suite atual: **26 testes**, cobrindo fitting, builders, RK4, correlation, parts, compliance, CSV/Parquet round-trip.

## Build e release

- CI: push/PR → format check + build + test + coverage gate + vuln scan + Codecov + CodeQL.
- Release: tag `v*.*.*` → publish self-contained para win-x64, linux-x64, osx-arm64, osx-x64 → zip → GitHub Release.

## Extensibilidade

Para adicionar novo módulo analítico:
1. Crie interface em `AeroLab.Core/Abstractions/`.
2. Implemente em `AeroLab.Analysis/<Module>/`.
3. Adicione ViewModel em `src/AeroLab.App/ViewModels/`, View em `Views/`, registre no `Program.BuildServices`.
4. Cobertura ≥80% com testes em `tests/AeroLab.Tests/<Module>/`.
