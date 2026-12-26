// Serves the repository to the recorder's browser and builds the terminal page for a cast.
import fs from 'node:fs';
import http from 'node:http';
import path from 'node:path';
import { COLOR } from './brand.mjs';

const TYPES = { '.html': 'text/html', '.js': 'text/javascript', '.mjs': 'text/javascript', '.css': 'text/css',
  '.json': 'application/json', '.svg': 'image/svg+xml', '.png': 'image/png', '.jpg': 'image/jpeg' };

const terminalPage = (src, title, rows) => `<!doctype html>
<meta charset="utf-8">
<link rel="stylesheet" href="/public/vendor/asciinema-player/asciinema-player.css">
<style>
  #vg-pointer { display: none }
  body { margin: 0; height: 100vh; display: grid; place-items: center; background: ${COLOR.ground}; font-family: Outfit, sans-serif }
  .window { width: 1376px; border-radius: 14px; background: ${COLOR.panel}; border: 1px solid rgb(237 239 247 / .12); overflow: hidden }
  .bar { padding: 12px 20px; color: ${COLOR.muted}; font-size: 18px; border-bottom: 1px solid rgb(237 239 247 / .1) }
  #screen { height: 620px; padding: 8px 12px }
  .asciinema-player-theme-kostyl { --term-color-foreground: ${COLOR.ink}; --term-color-background: ${COLOR.panel};
    --term-color-0: #3a3f5c; --term-color-1: #ff4d6d; --term-color-2: #4ade9a; --term-color-3: #f2b230;
    --term-color-4: #7c86d0; --term-color-5: #a78bfa; --term-color-6: #6fd3e0; --term-color-7: ${COLOR.ink} }
</style>
<div class="window"><div class="bar">${title.replace(/</g, '&lt;') || 'Термінал'}</div><div id="screen"></div></div>
<script src="/public/vendor/asciinema-player/asciinema-player.min.js"></script>
<script>
  window.vgMarks = 0;
  window.vgEnded = false;
  document.fonts.load('16px "JetBrains Mono"').then(() => {
    const player = AsciinemaPlayer.create(${JSON.stringify(src)}, document.getElementById('screen'), {
      fit: 'both', rows: ${rows}, controls: false, pauseOnMarkers: true, idleTimeLimit: 1.2, theme: 'kostyl', preload: true,
      terminalFontFamily: "'JetBrains Mono', monospace",
    });
    player.addEventListener('marker', () => window.vgMarks++);
    player.addEventListener('ended', () => (window.vgEnded = true));
    window.vgPlayer = player;
    window.vgReady = true;
  });
</script>`;

export function serve(root = '/repo', port = 8765) {
  const server = http.createServer((request, response) => {
    const url = new URL(request.url, 'http://localhost');
    if (url.pathname === '/__terminal') {
      response.writeHead(200, { 'content-type': 'text/html; charset=utf-8' });
      return response.end(terminalPage(url.searchParams.get('src'), url.searchParams.get('title') ?? '', Number(url.searchParams.get('rows')) || 18));
    }
    const file = path.join(root, path.normalize(decodeURIComponent(url.pathname)));
    if (!file.startsWith(root) || !fs.existsSync(file) || fs.statSync(file).isDirectory()) {
      response.writeHead(404);
      return response.end();
    }
    response.writeHead(200, { 'content-type': TYPES[path.extname(file)] ?? 'application/octet-stream' });
    fs.createReadStream(file).pipe(response);
  });
  return new Promise((resolve) => server.listen(port, () => resolve(server)));
}
