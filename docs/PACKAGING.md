# Packaging e Distribuição

## Estado atual

| Plataforma | Artefato | Status |
|------------|----------|--------|
| Windows (win-x64) | `AeroLab-win-x64-<tag>.zip` + `sbom.xml` | ✅ |
| Linux (linux-x64) | `AeroLab-linux-x64-<tag>.zip` + `.tar.gz` + `sbom.xml` | ✅ |
| macOS ARM (osx-arm64) | `AeroLab-osx-arm64-<tag>.zip` + `sbom.xml` | ✅ |
| macOS Intel (osx-x64) | `AeroLab-osx-x64-<tag>.zip` + `sbom.xml` | ✅ |
| Windows MSI/MSIX | — | ⏳ pendente |
| macOS `.app` + `.dmg` | — | ⏳ pendente |
| Linux AppImage/`.deb` | — | ⏳ pendente |

## SBOM

CycloneDX XML gerado por plataforma em cada release (`sbom.xml` dentro do zip). Uso:

```bash
cyclonedx-cli convert --input sbom.xml --output-format json
```

## Installers nativos (roadmap)

### Windows MSIX
- Requer `MakeAppx.exe` (Windows SDK) no runner `windows-latest` (já disponível).
- Package identity + certificado auto-assinado para dev; certificado EV para produção.
- Arquivo `Package.appxmanifest` em `tools/installer/windows/`.

### macOS `.app` + `.dmg`
- Estrutura `.app` via `dotnet publish --self-contained` + `Info.plist`.
- `.dmg` via `create-dmg` (Homebrew).
- **Code signing** exige `Developer ID Application` cert; **notarização** via `notarytool` exige Apple ID + app-specific password.
- Secrets GitHub: `APPLE_CERT_P12`, `APPLE_CERT_PASSWORD`, `APPLE_NOTARY_USER`, `APPLE_NOTARY_PASSWORD`, `APPLE_TEAM_ID`.

### Linux AppImage / Flatpak / `.deb`
- AppImage mais simples (single binary, sem root).
- `appimagetool` disponível via release do AppImageKit.
- Estrutura `.AppDir` em `tools/installer/linux/`.

### Decisão

Installers nativos exigem secrets de assinatura fora do alcance deste repositório. O .tar.gz + .zip atuais são suficientes para distribuição inicial. Atualizar este doc ao provisionar certs.
