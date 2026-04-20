# Changelog

Formato: [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) · Versionamento: [SemVer](https://semver.org/lang/pt-BR/).

## [Unreleased]

### Added
- Projeto `tests/AeroLab.Benchmarks/` (BenchmarkDotNet) com benchmark `AeroMapBenchmarks` cobrindo `AeroMapBuilder.Build`.
- `docs/PACKAGING.md` com roadmap de installers nativos (MSIX/DMG/AppImage).
- SBOM CycloneDX por plataforma anexado às releases.
- Artefato `.tar.gz` extra para Linux.
- `GenerateDocumentationFile=true` nas 4 libs (`Core/Analysis/Data/Compliance`); XML docs adicionados às abstrações principais.
- Async de compute Flow: `Task.Run` na geração de streamlines para liberar a UI.
- `.editorconfig` com estilo C# moderno e `dotnet_diagnostic` tunado.
- Analisadores `.NET Analyzers` com `AnalysisMode=Recommended` em `Directory.Build.props`.
- Step `dotnet format --verify-no-changes` no CI.
- Logging estruturado com **Serilog** (Console + File rotativo diário em `%LOCALAPPDATA%/AeroLab/logs/`).
- Handlers globais: `AppDomain.UnhandledException`, `TaskScheduler.UnobservedTaskException` e `Dispatcher.UIThread.UnhandledException` com diálogo amigável.
- `dependabot.yml` (NuGet + GitHub Actions, weekly, grouped).
- Workflow **CodeQL** (`security-and-quality`).
- Auditoria de vulnerabilidades NuGet no CI (`dotnet list package --vulnerable`).
- Documentação: `CONTRIBUTING.md`, `CODE_OF_CONDUCT.md`, `CHANGELOG.md`, `docs/ARCHITECTURE.md`, `docs/DOMAIN.md`.

### Changed
- `README.md` com badges adicionais e link para nova documentação.

## [0.1.0] - Pre-release

Base funcional com 5 módulos (Aero Map, Correlation, ATR Compliance, Parts, Flow 3D), cobertura ≥80%, CI+CD multi-OS, Parquet/CSV/sessions.
