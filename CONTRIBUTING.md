# Contribuindo com o AeroLab

Obrigado pelo interesse! Este guia descreve como propor mudanças, manter o código consistente e passar na CI.

## Pré-requisitos

- **.NET SDK 8.0** (`dotnet --info` deve reportar 8.0.x)
- **git** e uma conta GitHub com SSH/HTTPS configurado
- Em Linux: `glibc ≥ 2.33` para o Skia/Avalonia

## Setup

```bash
git clone https://github.com/<org>/f1-software.git
cd f1-software
dotnet restore AeroLab.sln
dotnet build AeroLab.sln -c Release
dotnet test tests/AeroLab.Tests/AeroLab.Tests.csproj
```

## Fluxo de trabalho

1. Crie uma branch a partir de `main`: `git checkout -b feat/short-name` ou `fix/short-name`.
2. Escreva código + testes (manter cobertura ≥ 80% em `AeroLab.Analysis` e `AeroLab.Compliance`).
3. Rode `dotnet format AeroLab.sln` antes do commit.
4. Commits em **Conventional Commits**: `feat(flow): add streamline seeding`, `fix(compliance): accrual cap off-by-one`.
5. Abra PR contra `main` com descrição, screenshots (UI) e checklist de teste.

## Qualidade

A CI valida automaticamente:

- `dotnet format --verify-no-changes` (formatação/style)
- Build em `Release` com `TreatWarningsAsErrors=true`
- Testes xUnit + cobertura ≥ 80% (`scripts/check_coverage_gate.py`)
- Auditoria de vulnerabilidades NuGet
- CodeQL (security-and-quality)

Rode localmente antes do push:

```bash
dotnet format AeroLab.sln --verify-no-changes --severity error
dotnet build AeroLab.sln -c Release
dotnet test tests/AeroLab.Tests/AeroLab.Tests.csproj -c Release --collect:"XPlat Code Coverage"
```

## Estilo

- Seguir `.editorconfig` (chaves sempre, `var` quando óbvio, file-scoped namespace).
- Sem comentários redundantes — nomes expressivos em vez disso.
- XML docs nas APIs públicas das libs (`AeroLab.Core/Analysis/Data/Compliance`).
- DTOs como `record` imutáveis; serviços injetados via DI.

## Arquitetura

Leia [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) antes de adicionar um novo módulo; [docs/DOMAIN.md](docs/DOMAIN.md) para termos de aerodinâmica/F1.

## Reportar bugs / pedir features

Abra uma issue com:

- Versão do AeroLab (tag ou commit SHA)
- OS e versão do .NET
- Passos para reproduzir (ou CSV/Parquet mínimos)
- Log esperado em `%LOCALAPPDATA%/AeroLab/logs/` (Windows) ou `~/.local/share/AeroLab/logs/` (Linux/macOS)

## Código de conduta

Veja [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md).
