"""Знімок публічної сторінки GitHub без входу, з пронумерованими рамками.

uv run -q --with playwright python ghshot.py <url> <out.png> <висота> "<css1>|<css2>" ...
Кожен наступний аргумент — одна рамка: вона охоплює всі перелічені через | елементи.
Селектори Playwright: css або text=...
Аргумент "click:<селектор>" спочатку натискає на елемент (наприклад, розгорнути налаштування).
"""
import sys

from playwright.sync_api import sync_playwright

DRAW = """([x, y, w, h, n]) => {
  const box = document.createElement('div');
  box.style.cssText = `position:absolute;left:${x - 6}px;top:${y + scrollY - 6}px;width:${w + 12}px;height:${h + 12}px;`
    + 'border:2px solid #2563eb;border-radius:8px;box-sizing:border-box;pointer-events:none;z-index:2147483647';
  const num = document.createElement('div');
  num.textContent = n;
  num.style.cssText = 'position:absolute;left:-12px;top:-12px;width:24px;height:24px;border-radius:50%;'
    + 'background:#2563eb;color:#fff;font:700 14px/24px system-ui;text-align:center';
  box.appendChild(num);
  document.body.appendChild(box);
}"""

url, out, height, *marks = sys.argv[1:]
with sync_playwright() as p:
    browser = p.chromium.launch(channel="chrome", headless=True)
    page = browser.new_page(
        viewport={"width": 1280, "height": int(height)}, device_scale_factor=2, color_scheme="light", locale="en-US"
    )
    page.goto(url, wait_until="networkidle")
    page.wait_for_timeout(2500)
    for click in [m[6:] for m in marks if m.startswith("click:")]:
        page.locator(click).first.click()
        page.wait_for_timeout(1000)
    for number, mark in enumerate([m for m in marks if not m.startswith("click:")], 1):
        boxes = []
        for selector in mark.split("|"):
            element = page.locator(selector).first
            boxes.append(element.bounding_box(timeout=5000))
        x0 = min(b["x"] for b in boxes)
        y0 = min(b["y"] for b in boxes)
        x1 = max(b["x"] + b["width"] for b in boxes)
        y1 = max(b["y"] + b["height"] for b in boxes)
        page.evaluate(DRAW, [x0, y0, x1 - x0, y1 - y0, number])
    page.screenshot(path=out)
    browser.close()
