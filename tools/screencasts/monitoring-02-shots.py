"""Скріншоти сторінки стану HAProxy для лекції «Health Checks» з пронумерованими позначками.

Потрібне запущене демо samples/aspnet/monitoring/02-health-checks. Скрипт сам зупиняє базу
та виводить копію api-2, а наприкінці повертає все назад.
Запуск: uv run --with playwright --with pillow python tools/screencasts/monitoring-02-shots.py
"""
import io
import subprocess
from pathlib import Path

from PIL import Image
from playwright.sync_api import sync_playwright

ROOT = Path(__file__).resolve().parents[2]
DEMO = ROOT / "samples/aspnet/monitoring/02-health-checks"
OUT = ROOT / "public/images/csharp/aspnet/monitoring/health-checks"

BADGE = """([row, n]) => {
  const box = row.getBoundingClientRect();
  const add = (css, text) => {
    const node = document.createElement('div');
    node.textContent = text;
    node.style.cssText = 'position:absolute;z-index:999999;pointer-events:none;' + css;
    document.body.append(node);
  };
  add(`left:${box.x}px;top:${box.y + window.scrollY - 1}px;width:${box.width}px;height:${box.height + 2}px;`
    + 'border:2px solid #DC2626;box-sizing:border-box', '');
  add(`left:${Math.max(0, box.x - 20)}px;top:${box.y + window.scrollY + box.height / 2 - 9}px;width:18px;height:18px;`
    + 'border-radius:50%;background:#DC2626;color:#fff;font:700 12px/18px sans-serif;text-align:center', String(n));
}"""


def compose(*args):
    subprocess.run(["docker", "compose", *args], cwd=DEMO, check=True, capture_output=True)


def shot(page, name):
    page.goto("http://localhost:8404/")
    table = page.locator("table.tbl").filter(has_text="api-1")
    for number, server in enumerate(("api-1", "api-2"), 1):
        page.evaluate(BADGE, [table.locator("tr", has_text=server).element_handle(), number])
    box = table.bounding_box()
    # Середні стовпці (черги, байти) не потрібні: склеюємо назви копій зі стовпцями стану.
    name_cell = table.locator("tr", has_text="api-1").locator("td").nth(1).bounding_box()
    status = table.get_by_text("Status", exact=True).bounding_box()
    top, height = box["y"] - 4, box["height"] + 8
    parts = []
    for left, right in ((box["x"] - 26, name_cell["x"] + name_cell["width"]), (status["x"], box["x"] + box["width"] + 6)):
        data = page.screenshot(full_page=True, clip={"x": left, "y": top, "width": right - left, "height": height})
        parts.append(Image.open(io.BytesIO(data)))
    joined = Image.new("RGB", (sum(part.width for part in parts), parts[0].height), "white")
    joined.paste(parts[0], (0, 0))
    joined.paste(parts[1], (parts[0].width, 0))
    joined.save(OUT / name)


with sync_playwright() as playwright:
    browser = playwright.chromium.launch(channel="chrome")
    page = browser.new_page(viewport={"width": 1500, "height": 700}, device_scale_factor=2)
    # без автооновлення, інакше позначки зникнуть посеред знімка
    page.route("http://localhost:8404/**", lambda route: route.fulfill(
        response=(response := route.fetch()),
        body=response.text().replace('http-equiv="refresh"', 'http-equiv="x-off"')))

    compose("exec", "-T", "api1", "rm", "-f", "/tmp/drain")
    compose("exec", "-T", "api2", "rm", "-f", "/tmp/drain")
    page.wait_for_timeout(8000)
    shot(page, "05-haproxy-up.png")

    compose("exec", "-T", "api2", "touch", "/tmp/drain")
    page.wait_for_timeout(8000)
    shot(page, "06-haproxy-drain.png")
    compose("exec", "-T", "api2", "rm", "/tmp/drain")

    compose("stop", "db")
    page.wait_for_timeout(10000)
    shot(page, "07-haproxy-db-down.png")
    compose("start", "db")
    browser.close()
