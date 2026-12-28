# Scaffolder — Distribution & Packaging

Ce dossier contient les fichiers de packaging pour toutes les plateformes de distribution.
**GitHub Releases est la source de vérité** : à chaque tag `vX.Y.Z`, `.github/workflows/release-all.yml`
publie les binaires puis régénère automatiquement les manifests ci-dessous avec la version du tag
et les vrais SHA-256 calculés sur les archives publiées. Aucune version ni empreinte n'est figée.

## Plateformes supportées

| Plateforme | Dossier / fichier | Statut |
|---|---|---|
| GitHub Releases | `.github/workflows/release-all.yml` | ✅ Configuré |
| Vercel (docs) | `scaffold-docs/` | ✅ Configuré |
| npm (OIDC trusted publisher) | `packaging/npm/` | ✅ Configuré |
| Homebrew | `packaging/homebrew/` + `akaletekoffilevis/homebrew-tap` | ✅ Configuré |
| Scoop | `packaging/scoop/` + `akaletekoffilevis/scoop-bucket` | ✅ Configuré |
| Chocolatey | `packaging/chocolatey/` | ✅ Configuré |
| Snap | `packaging/snap/` | ⏳ En attente d'enregistrement `snapcraft register scaffold` |
| Flatpak | `packaging/flatpak/` | ⏳ En attente de PR sur Flathub |
| Docker (GHCR) | `Dockerfile` | ✅ Configuré |
| apt (.deb) | Workflow `release-all.yml` | ✅ Configuré |
| winget | Workflow `release-all.yml` | ✅ Configuré |

## Secrets GitHub requis

| Secret | Description | Plateforme |
|---|---|---|
| `GH_PAT` | Personal Access Token GitHub (repo + workflow) | Homebrew, Scoop |
| `WINGET_TOKEN` | Token GitHub pour winget (fine-grained PAT) | winget |
| `CHOCOLATEY_API_KEY` | Clé API Chocolatey | Chocolatey |
| `GITHUB_TOKEN` | Fourni automatiquement par GitHub Actions | Release, Docker, npm OIDC |

> npm utilise le **trusted publisher OIDC** (`npm publish --provenance`, permission `id-token: write`).
> Aucun `NPM_TOKEN` n'est requis ; la connexion « GitHub Actions » doit être configurée sur npmjs.com
> pour le dépôt `akaletekoffilevis/Scaffolder-CLI`, workflow `release-all.yml`.

## Installation par plateforme

### npm
```bash
npm install -g @akaletekoffilevis/scaffold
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
wget https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/latest/download/scaffold_<VERSION>_amd64.deb
sudo dpkg -i scaffold_<VERSION>_amd64.deb
```
`<VERSION>` est le numéro de la dernière release (sans le `v`), visible sur la page Releases.

### Script universel
```bash
# Linux / macOS
curl -fsSL https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/latest/download/install.sh | bash

# Windows (PowerShell)
irm https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/latest/download/install.bat -OutFile install.bat
.\install.bat
```

## Interface terminal (OpenTUI)

L'interface TUI est compilée avec Bun (`tui/`, `@opentui/core@0.9.19`) en exécutable autonome
par plateforme, compressé en gzip et intégré comme ressource dans le binaire .NET AOT.
L'utilisateur final n'a **besoin ni de Bun ni de Node.js** : un seul exécutable par plateforme suffit.
`win-x86` n'a pas de build TUI (limite de Bun) et affiche la liste des commandes CLI à la place.

La bibliothèque native OpenTUI inclut FFmpeg sous licence LGPL-2.1+ ; `LICENSE-FFMPEG` et
`FFMPEG-SOURCE.md` sont publiés dans chaque release GitHub.

## Mise à jour automatique

Toutes les installations (sauf Docker) bénéficient de la mise à jour automatique :
- Vérification au lancement (max 1 fois / 24 h).
- Téléchargement en arrière-plan.
- Application au prochain lancement.
- Notification OS.

## Publication d'une nouvelle version

1. Mettre à jour `<Version>` et `<InformationalVersion>` dans `Scaffolder/Scaffolder.csproj`.
2. Commit + tag + push : `git tag vX.Y.Z && git push origin vX.Y.Z`.
3. GitHub Actions compile les 8 RID, publie la release, puis régénère et pousse tous les manifests
   avec les SHA-256 réels (npm, Homebrew, Scoop, Chocolatey, Snap, Flatpak, Docker, apt, winget).
