// What a scenario can do on the screen: a visible pointer, typing, key badges, scrolling, a spotlight,
// VS Code commands and terminal playback.
import { COLOR } from './brand.mjs';

const ease = (t) => (t < 0.5 ? 4 * t * t * t : 1 - (-2 * t + 2) ** 3 / 2);
export const sleep = (ms) => new Promise((resolve) => setTimeout(resolve, Math.max(0, ms)));
const KEY_NAMES = { Control: 'Ctrl', Meta: 'Win', ArrowDown: '↓', ArrowUp: '↑', ArrowLeft: '←', ArrowRight: '→', Escape: 'Esc' };

/** Runs in the page: draws the pointer, the click ring, the spotlight and the key badge above everything. */
export function overlay({ gold, ink, panel }) {
  const start = () => {
    const style = document.createElement('style');
    style.textContent = `
      ::-webkit-scrollbar { display: none }
      #vg-pointer, #vg-spot, #vg-keys, .vg-ring { position: fixed; pointer-events: none; left: 0; top: 0; z-index: 2147483647 }
      #vg-pointer { width: 19px; height: 28px; filter: drop-shadow(0 1px 2px rgb(0 0 0 / .35)) }
      #vg-spot { z-index: 2147483646; border-radius: 12px; outline: 3px solid ${gold}; opacity: 0;
        box-shadow: 0 0 0 200vmax rgb(10 11 23 / .42); transition: all .35s ease }
      #vg-keys { left: 50%; top: auto; bottom: 28px; transform: translateX(-50%); padding: 10px 20px; border-radius: 12px;
        background: ${panel}; color: ${ink}; border: 1px solid ${gold}; font: 500 24px Outfit, sans-serif; opacity: 0;
        transition: opacity .2s ease; white-space: nowrap }
      .vg-ring { width: 36px; height: 36px; margin: -18px 0 0 -18px; border-radius: 50%; border: 3px solid ${gold};
        animation: vg-ring .5s ease-out forwards }
      @keyframes vg-ring { from { transform: scale(.3); opacity: 1 } to { transform: scale(1.3); opacity: 0 } }`;
    const make = (id) => Object.assign(document.createElement('div'), { id });
    const spot = make('vg-spot');
    const keys = make('vg-keys');
    const pointer = make('vg-pointer');
    // parsed as a document of its own: pages with a Trusted Types policy (VS Code) refuse innerHTML
    const arrow = new DOMParser().parseFromString(
      '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 13 19" width="19" height="28"><path d="M1 1v15l3.6-3.4 2.4 5.6 2.9-1.3-2.4-5.4H12.5z" fill="#fff" stroke="#000" stroke-width="1.1" stroke-linejoin="round"/></svg>',
      'image/svg+xml',
    ).documentElement;
    pointer.append(document.importNode(arrow, true));
    document.documentElement.append(style, spot, keys, pointer);
    const place = (x, y) => {
      pointer.style.transform = `translate(${x}px, ${y}px)`;
      sessionStorage.setItem('vg-pointer', JSON.stringify([x, y]));
    };
    place(...JSON.parse(sessionStorage.getItem('vg-pointer') ?? '[720, 420]'));
    addEventListener('mousemove', (event) => place(event.clientX, event.clientY), true);
    addEventListener('mousedown', (event) => {
      const ring = document.createElement('div');
      ring.className = 'vg-ring';
      ring.style.left = `${event.clientX}px`;
      ring.style.top = `${event.clientY}px`;
      document.documentElement.append(ring);
      setTimeout(() => ring.remove(), 600);
    }, true);
    window.vgSpot = (box) => {
      if (!box) {
        spot.style.opacity = '0';
        return;
      }
      Object.assign(spot.style, { opacity: '1', left: `${box.x}px`, top: `${box.y}px`, width: `${box.width}px`, height: `${box.height}px` });
    };
    window.vgKeys = (text) => {
      if (text) keys.textContent = text;
      keys.style.opacity = text ? '1' : '0';
    };
  };
  if (document.readyState === 'loading') addEventListener('DOMContentLoaded', start);
  else start();
}

export class Stage {
  constructor(page) {
    this.page = page;
    this.pointer = { x: 720, y: 420 };
    this.lineStart = 0;
    this.lineLength = 0;
    this.clicks = [];
  }

  /** Waits until this share of the current line has been spoken. */
  at(share) {
    return sleep(this.lineStart + share * this.lineLength - Date.now());
  }

  wait(ms) {
    return sleep(ms);
  }

  async box(target) {
    await target.waitFor({ state: 'visible' });
    return target.boundingBox();
  }

  /** Glides the pointer to an element or a point. */
  async move(target, { x: shareX = 0.5, y: shareY = 0.5 } = {}) {
    let point = target;
    if (typeof target.boundingBox === 'function') {
      const box = await this.box(target);
      point = { x: box.x + box.width * shareX, y: box.y + box.height * shareY };
    }
    const from = this.pointer;
    const distance = Math.hypot(point.x - from.x, point.y - from.y);
    const length = Math.min(850, 260 + distance * 0.55);
    const began = Date.now();
    for (;;) {
      const t = Math.min(1, (Date.now() - began) / length);
      const e = ease(t);
      await this.page.mouse.move(from.x + (point.x - from.x) * e, from.y + (point.y - from.y) * e);
      if (t === 1) break;
      await sleep(12);
    }
    this.pointer = point;
  }

  /** Clicks whatever is under the pointer; the click is also heard in the video. */
  async tap() {
    this.clicks.push(Date.now());
    await this.page.mouse.down();
    await sleep(90);
    await this.page.mouse.up();
    await sleep(250);
  }

  async click(target, where) {
    await this.reveal(target);
    await this.move(target, where);
    await sleep(180);
    await this.tap();
  }

  async type(target, text, delay = 55) {
    await this.click(target, { x: 0.25 });
    await this.page.keyboard.type(text, { delay });
  }

  /** Presses a shortcut and shows its name on screen. */
  async press(keys, { badge = true, hold = 1400 } = {}) {
    if (badge) {
      const label = keys.split('+').map((key) => KEY_NAMES[key] ?? (key.length === 1 ? key.toUpperCase() : key)).join(' + ');
      await this.page.evaluate((text) => window.vgKeys(text), label);
      await sleep(450);
    }
    await this.page.keyboard.press(keys);
    if (badge) {
      await sleep(hold);
      await this.page.evaluate(() => window.vgKeys(''));
    }
  }

  async reveal(target) {
    const box = await this.box(target);
    const view = await this.page.evaluate(() => innerHeight);
    if (box.y >= 56 && box.y + box.height <= view - 8) return;
    await this.scrollBy(box.y - Math.max(72, (view - box.height) / 2));
  }

  async scrollBy(distance, ms = 900) {
    await this.page.evaluate(
      ([distance, ms]) =>
        new Promise((resolve) => {
          const from = scrollY;
          const began = performance.now();
          const step = (now) => {
            const t = Math.min(1, (now - began) / ms);
            scrollTo(0, from + distance * (t < 0.5 ? 2 * t * t : 1 - (-2 * t + 2) ** 2 / 2));
            if (t < 1) requestAnimationFrame(step);
            else resolve();
          };
          requestAnimationFrame(step);
        }),
      [distance, ms],
    );
  }

  async top() {
    const offset = await this.page.evaluate(() => scrollY);
    if (offset) await this.scrollBy(-offset);
  }

  /** Dims everything except this element; `null` lifts the dimming. */
  async spot(target, pad = 6) {
    if (!target) return this.page.evaluate(() => window.vgSpot(null));
    await this.reveal(target);
    const box = await this.box(target);
    await this.page.evaluate((b) => window.vgSpot(b), {
      x: box.x - pad,
      y: box.y - pad,
      width: box.width + pad * 2,
      height: box.height + pad * 2,
    });
  }

  // ---------- VS Code Web (forward its port in the scenario; folder is a path on the host) ----------

  async code(folder, port = 8089) {
    await this.page.goto(`http://localhost:${port}/?folder=${encodeURIComponent(folder)}`);
    await this.page.locator('.monaco-workbench').waitFor({ timeout: 120000 });
    await sleep(5000);
    // an untrusted folder shows a banner and keeps language servers off; trust only your own demo folders
    if (await this.page.getByText('Restricted Mode').first().isVisible()) {
      await this.command('Workspaces: Manage Workspace Trust');
      await sleep(1500);
      await this.page.getByRole('button', { name: 'Trust', exact: true }).first().click();
      await sleep(3000);
      await this.page.keyboard.press('Escape'); // the trust window is modal
      await sleep(800);
    }
    // VS Code Web remembers the tabs of earlier runs
    await this.command('View: Close All Editors');
  }

  async command(name) {
    await this.page.keyboard.press('F1');
    await sleep(600);
    await this.page.keyboard.type(name, { delay: 45 });
    await sleep(800);
    await this.page.keyboard.press('Enter');
    await sleep(1000);
  }

  async openFile(name) {
    await this.press('Control+P', { badge: false });
    await sleep(600);
    await this.page.keyboard.type(name, { delay: 60 });
    await sleep(900);
    await this.page.keyboard.press('Enter');
    await sleep(900);
  }

  async gotoLine(line, column = 1) {
    await this.page.keyboard.press('Control+G');
    await sleep(500);
    await this.page.keyboard.type(`${line}:${column}`, { delay: 80 });
    await this.page.keyboard.press('Enter');
    await sleep(600);
  }

  // ---------- terminal casts of the site (public/casts/…) ----------

  /** Opens a cast and stops right before its first command. */
  async terminal(cast, title = '', { rows = 18 } = {}) {
    const query = new URLSearchParams({ src: cast, title, rows: String(rows) });
    await this.page.goto(`http://localhost:8765/__terminal?${query}`);
    await this.page.waitForFunction(() => window.vgReady);
    await this.command_();
  }

  /** Plays the next command of the cast with its output. */
  async run() {
    await this.command_();
  }

  async command_() {
    const before = await this.page.evaluate(() => window.vgMarks);
    await this.page.evaluate(() => (window.vgEnded ? null : window.vgPlayer.play()));
    await this.page.waitForFunction((n) => window.vgMarks > n || window.vgEnded, before, { timeout: 120000 });
  }
}

export const overlayColors = { gold: COLOR.gold, ink: COLOR.ink, panel: COLOR.panel };
