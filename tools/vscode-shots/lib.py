"""Скріншоти та відео з інструкцією для лекцій: VS Code (code serve-web) і будь-які сторінки в headless Chrome.

Запуск скриптів: uv run --with playwright python <скрипт>.py
Робоча папка (профіль браузера, кадри, дані serve-web): $KOSTYL_SHOTS_DIR або ~/.cache/kostyl-shots.
Кадр відео: 1280x720 CSS pt, масштаб 2x, тобто 2560x1440 @ 60 fps.
"""
import os
import shutil
import subprocess
from pathlib import Path

from playwright.sync_api import sync_playwright  # noqa: F401  (реекспорт для скриптів)

REPO = Path(__file__).resolve().parents[2]
WORK = Path(os.environ.get("KOSTYL_SHOTS_DIR", Path.home() / ".cache" / "kostyl-shots"))
WORK.mkdir(parents=True, exist_ok=True)
CODE_PORT = int(os.environ.get("KOSTYL_CODE_PORT", "8089"))

# ---------- браузер ----------

def open_page(p, url, profile="web", width=1280, height=720, scale=2, webview=False, **kw):
    """Постійний профіль: входи й налаштування зберігаються між запусками.

    webview=True: масштаб задає сам Chrome, а не емуляція Playwright. Інакше webview розширень
    VS Code (вкладені iframe) лишаються порожніми на знімку.
    """
    if webview:
        kw |= {"no_viewport": True, "args": [f"--force-device-scale-factor={scale}",
                                             f"--window-size={width},{height + 87}"]}
    else:
        kw |= {"viewport": {"width": width, "height": height}, "device_scale_factor": scale}
    ctx = p.chromium.launch_persistent_context(str(WORK / f"profile-{profile}"), channel="chrome", headless=True, **kw)
    pg = ctx.pages[0] if ctx.pages else ctx.new_page()
    pg.goto(url, wait_until="load", timeout=180000)
    return ctx, pg

def open_code(p, folder, width=1280, height=720, webview=False):
    """Відкриває папку у VS Code Web. Сервер: tools/vscode-shots/serve.sh."""
    ctx, pg = open_page(p, f"http://127.0.0.1:{CODE_PORT}/?folder={folder}", profile="code-webview" if webview else "code",
                        width=width, height=height, webview=webview)
    pg.wait_for_selector(".monaco-workbench", timeout=120000)
    pg.wait_for_timeout(5000)
    trust(pg)
    return ctx, pg

def trust(pg):
    """Restricted Mode вимикає мовний сервер. Викликати лише для власних демо-папок."""
    if not pg.get_by_text("Restricted Mode").first.is_visible():
        return
    command(pg, "Workspaces: Manage Workspace Trust")
    pg.wait_for_timeout(1500)
    pg.get_by_role("button", name="Trust", exact=True).first.click()
    pg.wait_for_timeout(3000)
    pg.keyboard.press("Escape"); pg.wait_for_timeout(800)  # вікно довіри модальне

def prepare_workspace(folder):
    """Кладе .vscode/settings.json для знімків у демо-папку."""
    target = Path(folder) / ".vscode"
    target.mkdir(exist_ok=True)
    shutil.copy(Path(__file__).with_name("settings.json"), target / "settings.json")

# ---------- керування VS Code ----------

def command(pg, name):
    pg.keyboard.press("F1"); pg.wait_for_timeout(600)
    pg.keyboard.type(name); pg.wait_for_timeout(800)
    pg.keyboard.press("Enter"); pg.wait_for_timeout(1200)

def open_file(pg, name):
    pg.keyboard.press("Meta+P"); pg.wait_for_timeout(800)
    pg.keyboard.type(name); pg.wait_for_timeout(1500)
    pg.keyboard.press("Enter"); pg.wait_for_timeout(1500)

def goto_line(pg, n, col=1):
    pg.keyboard.press("Control+G"); pg.wait_for_timeout(600)
    pg.keyboard.type(f"{n}:{col}"); pg.keyboard.press("Enter"); pg.wait_for_timeout(900)

def problems(pg):
    """Кількість помилок і попереджень у рядку стану разом."""
    return sum(int(x) for x in pg.locator("#status\\.problems").inner_text().split() if x.isdigit())

def ready(pg, file, want_problems=True, tries=80):
    """Відкриває файл без бічних панелей і чекає, доки кількість проблем перестане змінюватись."""
    command(pg, "View: Close All Editors")
    command(pg, "Notifications: Clear All Notifications")
    open_file(pg, file)
    if pg.locator(".part.sidebar").is_visible(): pg.keyboard.press("Meta+B"); pg.wait_for_timeout(600)
    if pg.locator(".part.panel").is_visible(): command(pg, "View: Close Panel")
    last, same = None, 0
    for _ in range(tries if want_problems else 4):
        pg.wait_for_timeout(2500)
        n = problems(pg)
        same = same + 1 if n == last else 0
        last = n
        if n > 0 and same >= 4: break
    command(pg, "Notifications: Clear All Notifications")
    return last

def line_token(pg, line_text, token):
    """bounding box токена в рядку редактора, що містить line_text."""
    line = pg.locator(".editor-instance .view-line", has_text=line_text).first
    return line.locator("span span", has_text=token).first.bounding_box()

def center(box):
    return box["x"] + box["width"] / 2, box["y"] + box["height"] / 2

# ---------- позначки на знімках ----------

_MARK_JS = """([boxes]) => {
  document.querySelectorAll('.kmark').forEach(e => e.remove());
  for (const [x,y,w,h,n] of boxes) {
    const b=document.createElement('div'); b.className='kmark';
    b.style.cssText=`position:fixed;left:${x}px;top:${y}px;width:${w}px;height:${h}px;border:3px solid #DC2626;border-radius:8px;z-index:100000;pointer-events:none;box-sizing:border-box`;
    const t=document.createElement('div'); t.textContent=Math.abs(n);
    t.style.cssText=`position:absolute;${n<0?'right':'left'}:-14px;top:-14px;width:26px;height:26px;border-radius:13px;background:#DC2626;color:#fff;font:700 15px/26px -apple-system,sans-serif;text-align:center`;
    b.appendChild(t); document.body.appendChild(b);
  }
}"""

def mark(pg, boxes):
    """boxes: [x, y, w, h, номер]; від'ємний номер ставить кружок праворуч."""
    pg.evaluate(_MARK_JS, [boxes])

def unmark(pg):
    pg.evaluate("() => document.querySelectorAll('.kmark').forEach(e => e.remove())")

def box_of(locator, n, pad=4):
    b = locator.bounding_box()
    return [b["x"] - pad, b["y"] - pad, b["width"] + 2 * pad, b["height"] + 2 * pad, n]

def shot(pg, out, crop=None):
    """Знімок сторінки; crop у пікселях знімка (CSS pt * scale)."""
    Path(out).parent.mkdir(parents=True, exist_ok=True)
    pg.screenshot(path=str(out))
    if crop:
        tmp = str(out) + ".tmp.png"
        os.replace(out, tmp)
        x0, y0, x1, y1 = crop
        subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-i", tmp, "-vf",
                        f"crop={x1 - x0}:{y1 - y0}:{x0}:{y0}", "-frames:v", "1", "-update", "1", str(out)], check=True)
        os.remove(tmp)

# ---------- відео ----------

_OVERLAY_JS = """() => {
  document.getElementById('kcur')?.remove(); document.getElementById('kcap')?.remove();
  const c=document.createElement('div'); c.id='kcur';
  c.innerHTML='<svg width="30" height="30" viewBox="0 0 24 24"><path d="M5 3l14 8-6.2 1.6L9.8 19z" fill="#111" stroke="#fff" stroke-width="1.6"/></svg>';
  c.style.cssText='position:fixed;left:900px;top:200px;z-index:200000;pointer-events:none';
  document.body.appendChild(c);
  const t=document.createElement('div'); t.id='kcap';
  t.style.cssText='position:fixed;left:50%;bottom:40px;transform:translateX(-50%);z-index:199999;pointer-events:none;background:#1E293B;color:#fff;font:600 23px/1.45 -apple-system,sans-serif;padding:13px 26px;border-radius:12px;white-space:nowrap;box-shadow:0 8px 28px rgba(0,0,0,.28);display:none';
  document.body.appendChild(t);
}"""

def _ease(t):
    return 1 - pow(1 - t, 3)  # швидкий старт, плавна зупинка

class Rec:
    """Покадровий запис із віртуальним часом: кадри чіткі, рух курсора рівний.

    cap(text) - підпис кроку; snap(sec) - тримати кадр; move(x, y) - рух курсора;
    scroll(dy, sec) - плавна прокрутка сторінки; save(out_base) - mp4, webm, png-постер.
    Після навігації на іншу сторінку викличте overlay().
    """
    def __init__(self, pg, name, fps=60):
        self.pg, self.fps = pg, fps
        self.dir = WORK / "video" / name
        shutil.rmtree(self.dir, ignore_errors=True)
        self.dir.mkdir(parents=True)
        self.frames = []
        self.pos = (900.0, 200.0)
        self.overlay()

    def overlay(self):
        self.pg.evaluate(_OVERLAY_JS)
        self.cursor(*self.pos)

    def cursor(self, x, y):
        self.pg.mouse.move(x, y)
        self.pg.evaluate("([x,y]) => { const c=document.getElementById('kcur'); c.style.left=(x-6)+'px'; c.style.top=(y-4)+'px'; }", [x, y])
        self.pos = (x, y)

    def cap(self, text):
        self.pg.evaluate("t => { const c=document.getElementById('kcap'); c.textContent=t; c.style.display='block'; }", text)

    def snap(self, seconds):
        path = self.dir / f"{len(self.frames):05d}.png"
        self.pg.screenshot(path=str(path), caret="initial")
        self.frames.append((str(path), seconds))

    def move(self, x, y, seconds=0.9):
        x0, y0 = self.pos
        n = max(2, int(seconds * self.fps))
        for i in range(1, n + 1):
            k = _ease(i / n)
            self.cursor(x0 + (x - x0) * k, y0 + (y - y0) * k)
            self.snap(1 / self.fps)

    def scroll(self, dy, seconds=0.8, selector=None):
        n = max(2, int(seconds * self.fps))
        done = 0.0
        for i in range(1, n + 1):
            target = dy * _ease(i / n)
            step = target - done
            done = target
            if selector:
                self.pg.evaluate("([s,d]) => document.querySelector(s).scrollBy(0,d)", [selector, step])
            else:
                self.pg.evaluate("d => window.scrollBy(0,d)", step)
            self.snap(1 / self.fps)

    def save(self, out_base):
        Path(out_base).parent.mkdir(parents=True, exist_ok=True)
        encode(self.frames, str(out_base), self.fps)

def encode(frames, out_base, fps=60):
    """Кожен кадр відео 1/fps окремим посиланням: concat з картинками округлює тривалість і гальмує рух."""
    seq = os.path.dirname(frames[0][0]) + "/seq"
    shutil.rmtree(seq, ignore_errors=True)
    os.makedirs(seq)
    t, n = 0.0, 0
    for path, sec in frames:
        t += sec
        while n < round(t * fps):
            os.symlink(path, f"{seq}/{n:06d}.png")
            n += 1
    base = ["ffmpeg", "-y", "-loglevel", "error", "-framerate", str(fps), "-i", f"{seq}/%06d.png",
            "-vf", "scale=2560:1440:flags=lanczos,format=yuv420p"]
    subprocess.run(base + ["-c:v", "libx264", "-preset", "slow", "-crf", "22", "-tune", "stillimage",
                           "-movflags", "+faststart", out_base + ".mp4"], check=True)
    subprocess.run(base + ["-c:v", "libvpx-vp9", "-crf", "36", "-b:v", "0", "-row-mt", "1", "-cpu-used", "2",
                           out_base + ".webm"], check=True)
    shutil.copy(frames[0][0], out_base + ".png")
    subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-i", out_base + ".mp4", "-vf",
                    f"fps=1/2.5,scale=640:360,tile=3x{max(1, -(-int(n / fps / 2.5 + 1) // 3))}:padding=6:color=red",
                    "-frames:v", "1", "-update", "1", str(WORK / "video" / (Path(out_base).name + "-sheet.png"))], check=True)
    print("frames", n, "seconds", round(n / fps, 2), "sheet", WORK / "video" / (Path(out_base).name + "-sheet.png"))
    for ext in (".mp4", ".webm", ".png"):
        print(ext, os.path.getsize(out_base + ext) // 1024, "KB")
