"""Перевірка сторінки лекції: сирі '::', картинки, касти, відео, якорі, внутрішні та зовнішні посилання, помилки консолі.

uv run --with playwright python tools/vscode-shots/check_page.py <шлях сторінки> [...]
Адреса dev-сервера: $KOSTYL_BASE (за замовчуванням http://localhost:3100).
"""
import os
import sys
import urllib.parse
import urllib.request

from playwright.sync_api import sync_playwright

BASE = os.environ.get("KOSTYL_BASE", "http://localhost:3100")
SHOTS = os.environ.get("KOSTYL_SHOTS_DIR", os.path.expanduser("~/.cache/kostyl-shots"))

def check(browser, path, seen_external):
    pg = browser.new_page(viewport={"width": 1440, "height": 900})
    errors = []
    pg.on("console", lambda m: m.type == "error" and errors.append(m.text[:200]))
    r = pg.goto(BASE + path, timeout=300000, wait_until="load")
    pg.wait_for_timeout(7000)
    for y in range(0, pg.evaluate("document.body.scrollHeight"), 700):
        pg.evaluate(f"window.scrollTo(0,{y})"); pg.wait_for_timeout(120)
    pg.wait_for_timeout(3000)
    bad = []
    text = pg.locator("main").inner_text()
    raw = [l for l in text.split("\n") if l.strip().startswith("::")][:5]
    if raw: bad.append(("raw ::", raw))
    broken = pg.evaluate("[...document.querySelectorAll('main img')].filter(i=>!i.complete||!i.naturalWidth).map(i=>i.src)")
    if broken: bad.append(("broken images", broken))
    videos = pg.evaluate("[...document.querySelectorAll('main video')].map(v=>[v.readyState, v.videoWidth, Math.round(v.duration)])")
    if any(v[0] < 1 for v in videos): bad.append(("video not loaded", videos))
    casts = pg.locator(".ap-player").count()
    declared = pg.locator(".tcast-zoom").count()
    if casts != declared: bad.append(("casts", (casts, declared)))
    links = pg.evaluate("[...document.querySelectorAll('main a[href]')].map(a=>a.getAttribute('href'))")
    missing = [h for h in sorted(set(links)) if h.startswith("#") and not pg.evaluate("id=>!!document.getElementById(id)", urllib.parse.unquote(h[1:]))]
    if missing: bad.append(("missing anchors", missing))
    for h in sorted({h for h in links if h.startswith(("/csharp/", "/tools/"))}):
        p, _, frag = h.partition("#")
        q = browser.new_page()
        res = q.goto(BASE + p, timeout=300000, wait_until="load"); q.wait_for_timeout(2000)
        ok = res.status == 200 and (not frag or q.evaluate("id=>!!document.getElementById(id)", urllib.parse.unquote(frag)))
        if not ok:
            ids = q.evaluate("[...document.querySelectorAll('h2[id],h3[id]')].map(e=>e.id)")[:40]
            bad.append(("link", (res.status, urllib.parse.unquote(h), ids)))
        q.close()
    for h in sorted({h for h in links if h.startswith("http")} - seen_external):
        seen_external.add(h)
        try:
            urllib.request.urlopen(urllib.request.Request(urllib.parse.quote(h, safe=":/?#=&%+"), headers={"User-Agent": "Mozilla/5.0 link-check"}), timeout=25)
        except Exception as e:
            if "github.com/arakviel/kostyl.dev/tree" not in h: bad.append(("external", (h, str(e)[:60])))
    if errors: bad.append(("console", errors[:6]))
    name = path.strip("/").replace("/", "-")
    pg.evaluate("window.scrollTo(0,0)"); pg.wait_for_timeout(300)
    pg.screenshot(path=f"{SHOTS}/page-{name}.png")
    imgs = pg.locator("main img").count()
    print(f"{r.status} {path}: images {imgs}, casts {casts}, videos {videos}, internal+external checked")
    for b in bad: print("   PROBLEM", b)
    if not bad: print("   OK")
    pg.close()

with sync_playwright() as p:
    b = p.chromium.launch(channel="chrome", headless=True)
    seen = set()
    for path in sys.argv[1:]:
        check(b, path, seen)
    b.close()
