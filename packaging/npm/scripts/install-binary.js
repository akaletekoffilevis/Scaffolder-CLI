const https = require('https');
const fs = require('fs');
const path = require('path');
const { execSync } = require('child_process');

const REPO = 'akaletekoffilevis/Scaffolder-CLI';
const VERSION = require('../package.json').version;

function getRid() {
  const os = process.platform;
  const arch = process.arch;
  if (os === 'linux') {
    // Detect musl
    try {
      const ldd = execSync('ldd --version 2>&1 || true').toString();
      if (ldd.toLowerCase().includes('musl')) return 'linux-musl-x64';
    } catch {}
    if (arch === 'arm64') return 'linux-arm64';
    return 'linux-x64';
  }
  if (os === 'darwin') {
    return arch === 'arm64' ? 'osx-arm64' : 'osx-x64';
  }
  if (os === 'win32') {
    return arch === 'arm64' ? 'win-arm64' : 'win-x64';
  }
  throw new Error('OS non supporté: ' + os);
}

const rid = getRid();
const asset = `scaffold-${rid}.tar.gz`;
const url = `https://github.com/${REPO}/releases/download/v${VERSION}/${asset}`;
const binDir = path.join(__dirname, '..', 'bin');
const binName = process.platform === 'win32' ? 'scaffold.exe' : 'scaffold';

if (!fs.existsSync(binDir)) fs.mkdirSync(binDir, { recursive: true });

console.log(`Téléchargement de ${asset}...`);
const file = path.join(binDir, asset);

function download(targetUrl, redirects = 5) {
  https.get(targetUrl, (res) => {
    if ([301, 302, 307, 308].includes(res.statusCode) && res.headers.location && redirects > 0) {
      res.resume();
      download(new URL(res.headers.location, targetUrl).toString(), redirects - 1);
      return;
    }
    if (res.statusCode !== 200) {
      console.error(`Erreur HTTP ${res.statusCode} pour ${targetUrl}`);
      process.exit(1);
    }
    const out = fs.createWriteStream(file);
    res.pipe(out);
    out.on('finish', () => {
      out.close();
      // Extract
      try {
        execSync(`tar -xzf "${file}" -C "${binDir}"`, { stdio: 'inherit' });
        fs.unlinkSync(file);
        fs.chmodSync(path.join(binDir, binName), 0o755);
        console.log('Scaffolder installé avec succès.');
      } catch (e) {
        console.error('Erreur d\'extraction:', e.message);
        process.exit(1);
      }
    });
  }).on('error', (e) => {
    console.error('Erreur de téléchargement:', e.message);
    process.exit(1);
  });
}

download(url);
