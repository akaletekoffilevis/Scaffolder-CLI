# Scaffolder — Distribution & Packaging

Ce dossier contient les fichiers de packaging pour toutes les plateformes de distribution.

## Plateformes supportées

| Plateforme | Dossier | Statut |
|---|---|---|
| GitHub Releases | `.github/workflows/release-all.yml` | ✅ Configuré |
| Vercel (docs) | `scaffold-docs/` | ✅ Configuré |
| npm | `packaging/npm/` | ✅ Configuré |
| Homebrew | `packaging/homebrew/` | ✅ Configuré |
| Scoop | `packaging/scoop/` | ✅ Configuré |
| Chocolatey | `packaging/chocolatey/` | ✅ Configuré |
| Snap | `packaging/snap/` | ✅ Configuré |
| Flatpak | `packaging/flatpak/` | ✅ Configuré |
| Docker (GHCR) | `Dockerfile` | ✅ Configuré |
| apt (.deb) | Workflow `release-all.yml` | ✅ Configuré |
| winget | Workflow `release-all.yml` | ✅ Configuré |

## Secrets GitHub requis

| Secret | Description | Plateforme |
|---|---|---|
| `NPM_TOKEN` | Token npm avec droits de publication | npm |
| `GH_PAT` | Personal Access Token GitHub (repo + workflow) | Homebrew, Scoop |
| `WINGET_TOKEN` | Token GitHub pour winget (fine-grained PAT) | winget |
| `GITHUB_TOKEN` | Fourni automatiquement par GitHub Actions | Docker, Release |

## Installation par plateforme

### npm
```bash
npm install -g scaffold-cli
```

### Homebrew
```bash
brew tap akaletekoffilevis/tap
brew install scaffold
```

### Scoop
```powershell
scoop bucket add scaffolder https://github.com/akaletekoffilevis/scoop-bucket
scoop install scaffold
```

### Chocolatey
```powershell
choco install scaffold
```

### winget
```powershell
winget install akaletekoffilevis.Scaffolder
```

### Snap
```bash
sudo snap install scaffold
```

### Flatpak
```bash
flatpak install flathub com.scaffolder.Scaffold
```

### Docker
```bash
docker pull ghcr.io/akaletekoffilevis/scaffolder:latest
docker run --rm ghcr.io/akaletekoffilevis/scaffolder --version
```

### apt (Debian/Ubuntu)
```bash
wget https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/latest/download/scaffold_2.6.0_amd64.deb
sudo dpkg -i scaffold_2.6.0_amd64.deb
```

### Script universel
```bash
# Linux / macOS
curl -fsSL https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/latest/download/install.sh | bash

# Windows (PowerShell)
irm https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/latest/download/install.bat -OutFile install.bat
.\install.bat
```

## Mise à jour automatique

Toutes les installations (sauf Docker) bénéficient de la mise à jour automatique :
- Vérification au lancement (max 1 fois / 24 h).
- Téléchargement en arrière-plan.
- Application au prochain lancement.
- Notification OS.

## Publication d'une nouvelle version

1. Mettre à jour la version dans `Scaffolder.csproj`, `package.json`, `scaffold.rb`, `scaffold.json`, `scaffold.nuspec`, `snapcraft.yaml`, `com.scaffolder.Scaffold.yml`.
2. Commit + tag + push : `git tag vX.Y.Z && git push origin vX.Y.Z`.
3. GitHub Actions publie automatiquement sur toutes les plateformes.
4. Vercel redéploie le site de docs.