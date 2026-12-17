# Scaffolder Desktop (Tauri)

Interface graphique desktop pour Scaffolder, basée sur Tauri v2.

## Prérequis
- Node.js 20+
- Rust toolchain (`rustup`)
- `@tauri-apps/cli` (installé via npm)

## Build
```bash
npm install
npm run tauri build
```

Le binaire est généré dans `src-tauri/target/release/`.

## Lancement en dev
```bash
npm run tauri dev
```

## Note
La compilation des dépendances Rust nécessite une connexion réseau (crates.io).
En environnement hors-ligne, le scaffold est prêt mais le build échoue au téléchargement des crates.
