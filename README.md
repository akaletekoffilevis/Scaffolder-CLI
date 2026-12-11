# Scaffolder

<p align="center">
  <img src="https://raw.githubusercontent.com/akaletekoffilevis/scaffold-docs/main/public/logo-horizontal.svg" alt="Scaffolder" width="500">
</p>

<p align="center">
  <b>Un seul binaire pour créer, lancer et maintenir des projets dans 15 écosystèmes</b><br>
  47 commandes · 33 templates · AOT natif · Linux, macOS, Windows
</p>

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/akaletekoffilevis/scaffold-docs/main/public/logo-minimal.svg">
    <img src="https://raw.githubusercontent.com/akaletekoffilevis/scaffold-docs/main/public/logo-light.svg" width="80" alt="Logo">
  </picture>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/version-2.5.0-blue?style=flat-square" alt="Version">
  <img src="https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&logo=dotnet" alt=".NET 10">
  <img src="https://img.shields.io/badge/AOT-ready-green?style=flat-square" alt="AOT">
  <img src="https://img.shields.io/badge/platform-linux%20%7C%20macOS%20%7C%20Windows-lightgrey?style=flat-square" alt="Platforms">
  <img src="https://img.shields.io/badge/license-MIT-yellow?style=flat-square" alt="License">
</p>

---

## Pourquoi Scaffolder

Créer un projet from scratch veut souvent dire : chercher la bonne commande pour chaque langage, recopier une structure, ajouter Docker, la CI, un `.gitignore`, puis recommencer pour le projet suivant. Scaffolder rassemble ces étapes dans **une CLI unique**, disponible en binaire natif, sans runtime à installer.

- **Un seul outil, 15 écosystèmes** — .NET, Node.js, Rust, Go, Python, Flutter, PHP, Ruby, Java/Kotlin, Swift, Zig, Scala, Crystal, Elixir, Haskell.
- **Tout le cycle de vie** — générer, ajouter un composant, lancer, tester, formater, auditer, conteneuriser, publier.
- **Deux interfaces en plus de la CLI** — un TUI (Terminal.Gui) et une interface web locale, pour ceux qui préfèrent cliquer.
- **Assistant IA contextuel** — il connaît le projet courant et propose les commandes adaptées.

## Sommaire

- [Installation](#installation)
- [Démarrage rapide](#démarrage-rapide)
- [Commandes](#commandes)
- [Templates et écosystèmes](#templates-et-écosystèmes)
- [Configuration](#configuration)
- [Développement](#développement)
- [Architecture](#architecture)
- [Documentation](#documentation)
- [Contribuer](#contribuer)
- [Licence](#licence)

## Installation

### Script d'installation (recommandé)

**Linux / macOS :**
```bash
curl -fsSL https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/latest/download/install.sh | bash
```

**Windows (PowerShell) :**
```powershell
irm https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/latest/download/install.bat -OutFile install.bat
.\install.bat
```

### Binaire direct

Télécharge le fichier correspondant à ta plateforme depuis la [dernière release](https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/latest) :

| Plateforme | Fichier |
|------------|---------|
| Linux x64 | `scaffold-linux-x64.tar.gz` |
| Linux musl-x64 | `scaffold-linux-musl-x64.tar.gz` |
| Linux ARM64 | `scaffold-linux-arm64.tar.gz` |
| macOS Intel | `scaffold-osx-x64.tar.gz` |
| macOS Apple Silicon | `scaffold-osx-arm64.tar.gz` |
| Windows x64 | `scaffold-win-x64.tar.gz` |
| Windows x86 | `scaffold-win-x86.tar.gz` |

```bash
tar -xzf scaffold-*.tar.gz
sudo mv scaffold /usr/local/bin/   # ou ~/.local/bin/
scaffold --version
```

### Depuis les sources

Prérequis : [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/akaletekoffilevis/Scaffolder-CLI.git
cd Scaffolder-CLI/Scaffolder
dotnet restore
dotnet publish -c Release -r linux-x64 --self-contained
./bin/Release/net10.0/linux-x64/publish/scaffold --version
```

### Mise à jour

```bash
scaffold upgrade
```

Les binaires sont vérifiés en **SHA-256** avant remplacement.

## Démarrage rapide

```bash
# Assistant interactif : choisit le template, la base de données, Docker…
scaffold new

# Générer une API REST .NET avec PostgreSQL et Docker
scaffold new --template webapi --name mon-api --db postgresql --docker

# Générer une stack complète React + API .NET + PostgreSQL
scaffold stack --name mon-app --frontend react --backend webapi --db postgres

# Ajouter un contrôleur au projet courant
scaffold add controller Users

# Vérifier l'environnement (SDK, outils, versions)
scaffold doctor

# Ouvrir l'interface web locale
scaffold ui

# Poser une question à l'assistant IA
scaffold ai ask "Comment ajouter l'authentification JWT ?"
```

## Commandes

### Créer et découvrir

| Commande | Rôle |
|----------|------|
| `new` | Créer un projet depuis un template |
| `init` | Initialiser Scaffolder dans un projet existant |
| `add` | Ajouter un composant (contrôleur, service, page…) |
| `generate` | Générer du code à partir d'un modèle |
| `template` | Lister, inspecter ou créer des templates |
| `stack` | Générer une stack frontend + backend + base de données |
| `list` | Lister les templates disponibles |
| `search` | Chercher un template par nom, catégorie ou tag |
| `suggest` | Suggérer un template adapté au besoin |

### Développer

| Commande | Rôle |
|----------|------|
| `run` | Lancer le projet |
| `build` | Compiler le projet |
| `test` | Exécuter les tests |
| `watch` | Recompiler à chaque modification |
| `clean` | Nettoyer les artefacts de build |
| `migrate` | Appliquer les migrations de base de données |
| `update-deps` | Mettre à jour les dépendances |

### Vérifier la qualité

| Commande | Rôle |
|----------|------|
| `doctor` | Diagnostiquer l'environnement et le projet |
| `audit` | Auditer la structure et les dépendances |
| `lint` | Analyser le code |
| `format` | Formater le code |
| `fix` | Appliquer les corrections automatiques |
| `compare` | Comparer deux projets ou templates |
| `explain` | Expliquer un fichier, une commande ou une erreur |

### Intégrer et publier

| Commande | Rôle |
|----------|------|
| `docker` | Générer un `Dockerfile` et un `docker-compose.yml` |
| `github` | Générer les workflows et fichiers GitHub |
| `ci` | Générer une configuration d'intégration continue |
| `vscode` | Générer la configuration VS Code |
| `workspace` | Gérer un workspace multi-projets |
| `deploy` | Préparer un déploiement |
| `plugin` | Installer et gérer des plugins |
| `registry` | Gérer les registres de templates |
| `completion` | Générer la complétion du shell |
| `store` | Parcourir le store de templates |

### Gérer le projet

| Commande | Rôle |
|----------|------|
| `project` | Informations et opérations sur le projet |
| `info` | Afficher la configuration détectée |
| `stats` | Statistiques du projet |
| `batch` | Exécuter une commande sur plusieurs projets |
| `config` | Lire et modifier la configuration |
| `env` | Gérer les variables d'environnement |
| `data` | Importer et exporter les données de configuration |
| `license` | Ajouter une licence |
| `version` | Afficher ou gérer la version |
| `upgrade` | Mettre à jour Scaffolder |

### Interfaces

| Commande | Rôle |
|----------|------|
| `tui` | Interface terminal (thème clair/sombre, menu F1–F9) |
| `ui` | Interface web locale |
| `ai` | Assistant IA en ligne de commande |

`bug` ouvre un rapport de bug prérempli.

## Templates et écosystèmes

**15 écosystèmes** couverts par les adaptateurs : .NET, Node.js, Rust, Go, Python, Flutter/Dart, PHP, Ruby, Elixir, JVM (Kotlin/Java), Swift, Zig, Haskell, Scala, Crystal.

**33 templates** prêts à l'emploi, dont :

- `.NET` : `webapi`, `blazor`, `console`, `classlib`, `maui`
- `Node` : `react`, `vue`, `svelte`, `solid`, `next`, `nuxt`, `express`, `nest`, `vite`
- `Python` : `fastapi`, `django`
- Autres : `laravel`, `rails`, `phoenix`, `flutter`, `cargo`, `go`, `gradle`, `swift`, `zig`, `haskell`, `scala`, `crystal`
- Transverse : `stack` (frontend + backend + base de données)

Le template `hello` génère un Hello World dans **16 langages**.

```bash
scaffold list                 # tous les templates
scaffold search api           # recherche par mot-clé
scaffold template stats       # statistiques des templates
```

## Configuration

La configuration vit dans `scaffolder.json`, à la racine du projet ou dans le dossier utilisateur.

```bash
scaffold config get
scaffold config set defaultTemplate webapi
scaffold config profile          # gérer plusieurs profils
scaffold env --type api          # génère .env et .env.example
```

La base de configuration locale est chiffrée en **AES-256**, avec une clé dérivée de la machine. `scaffold data export` produit un export réimportable sur une autre machine, et `scaffold data import` le restaure.

## Développement

```bash
# Compiler
dotnet build Scaffolder/Scaffolder.csproj

# Tests
dotnet test Scaffolder.Tests/Scaffolder.Tests.csproj

# Publier un binaire natif
dotnet publish Scaffolder/Scaffolder.csproj -c Release -r win-x64 --self-contained
```

Le projet cible **.NET 10** avec `PublishAot`, `Nullable` activé et `InvariantGlobalization`. Le binaire AOT pèse environ 17 MB.

## Architecture

```
Scaffolder/
├── src/
│   ├── Cli/           # RootCommand, parsing System.CommandLine
│   ├── Commands/      # une classe par commande (new, build, audit…)
│   ├── Adapters/      # un adaptateur par écosystème (dotnet, npm, cargo…)
│   ├── Services/      # templates, config, IA, Git, processus, mises à jour
│   ├── Tui/           # interface Terminal.Gui
│   └── Web/           # interface web locale
└── tests/             # Scaffolder.Tests
```

Chaque commande est enregistrée dans `RootFactory`, puis exposée automatiquement dans le TUI et l'interface web via `CliCatalog` : ajouter une commande suffit à la rendre disponible partout.

## Documentation

Documentation complète : **[scaffolder-cli.vercel.app](https://scaffolder-cli.vercel.app)**

## Contribuer

Les contributions sont bienvenues. Lis [CONTRIBUTING.md](CONTRIBUTING.md) et le [code de conduite](CODE_OF_CONDUCT.md) avant d'ouvrir une PR. Pour signaler une faille, voir [SECURITY.md](SECURITY.md).

## Licence

[MIT](LICENSE) © Koffi Lévis Akalete

---

<p align="center">
  <sub>Construit avec .NET 10, System.CommandLine, Spectre.Console et Terminal.Gui.</sub>
</p>
