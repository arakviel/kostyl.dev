"""Знімки демо-форми CodeVerifier та чату MockTelegramGateway з номерними позначками.

Потрібні запущені MockTelegramGateway (5161) і CodeVerifier (5160) з прикладу 08d-verification-codes,
база CodeVerifier має бути порожньою.
Запуск з кореня репозиторію:
  uv run --with playwright --with pillow python tools/screenshots/telegram-verification-codes/capture.py
"""
import io
import sys
import urllib.request
from pathlib import Path

from PIL import Image
from playwright.sync_api import sync_playwright

OUT = Path(__file__).resolve().parents[3] / "public/images/csharp/aspnet/notifications/telegram-verification-codes"
APP, MOCK = "http://localhost:5160", "http://localhost:5161"

MARK = """([selector, n, color, pad]) => {
  const el = typeof selector === 'string' ? document.querySelector(selector) : null;
  const r = el.getBoundingClientRect();
  const box = document.createElement('div');
  box.style.cssText = `position:absolute;left:${r.x + scrollX - pad}px;top:${r.y + scrollY - pad}px;width:${r.width + 2 * pad}px;height:${r.height + 2 * pad}px;border:3px solid ${color};border-radius:12px;box-sizing:border-box;pointer-events:none;z-index:9999`;
  const dot = document.createElement('div');
  dot.style.cssText = `position:absolute;right:-13px;top:-13px;width:26px;height:26px;border-radius:50%;background:${color};color:#fff;font:700 14px/26px Arial;text-align:center;box-shadow:0 0 0 2px #fff`;
  dot.textContent = n;
  box.appendChild(dot);
  document.body.appendChild(box);
}"""


def get(url, method="GET"):
    with urllib.request.urlopen(urllib.request.Request(url, method=method)) as response:
        return response.read().decode()


def card(page):
    box = page.locator("main").bounding_box()
    clip = {"x": box["x"] - 18, "y": box["y"] - 18, "width": box["width"] + 36, "height": box["height"] + 36}
    return Image.open(io.BytesIO(page.screenshot(clip=clip))).convert("RGB")


with sync_playwright() as playwright:
    browser = playwright.chromium.launch(channel="chrome")
    page = browser.new_page(viewport={"width": 460, "height": 520}, device_scale_factor=2)
    get(MOCK + "/", "DELETE")

    # Крок 1: номер
    page.goto(APP)
    page.fill("#phone", "050 123 45 67")
    page.evaluate(MARK, ["#start button", "1", "#2563eb", 5])
    first = card(page)

    # Крок 2: код
    page.reload()
    page.fill("#phone", "050 123 45 67")
    page.click("#start button")
    page.wait_for_selector("#check:not([hidden])")
    code = get(MOCK + "/codes/%2B380501234567")
    page.fill("#code", code)
    page.evaluate(MARK, ["#check button", "2", "#2563eb", 5])
    second = card(page)

    # Крок 3: підтверджено
    page.reload()
    page.fill("#phone", "+380991234567")
    page.click("#start button")
    page.wait_for_selector("#check:not([hidden])")
    page.fill("#code", get(MOCK + "/codes/%2B380991234567"))
    page.click("#check button")
    page.wait_for_selector("text=Номер підтверджено.")
    page.evaluate(MARK, ["#status", "3", "#16a34a", 5])
    third = card(page)

    cards = [first, second, third]
    gap = 24
    canvas = Image.new("RGB", (sum(c.width for c in cards) + gap * 2, max(c.height for c in cards)), "#eef2ff")
    x = 0
    for image in cards:
        canvas.paste(image, (x, (canvas.height - image.height) // 2))
        x += image.width + gap
    canvas.save(OUT / "01-demo-form.png")

    # Чат імітації: прочитаний, протермінований та SMS-резерв
    get(MOCK + "/", "DELETE")
    for phone in ("+380631234567", "+380931234503", "+380671234500"):
        request = urllib.request.Request(
            APP + "/verification", data=f'{{"phone":"{phone}"}}'.encode(),
            headers={"Content-Type": "application/json"})
        urllib.request.urlopen(request).read()
    page.wait_for_timeout(3500)
    wide = browser.new_page(viewport={"width": 960, "height": 560}, device_scale_factor=2)
    wide.goto(MOCK)
    wide.evaluate(MARK, [".phone:nth-child(1) .bubble:nth-child(1)", "1", "#dc2626", 3])
    wide.evaluate(MARK, [".phone:nth-child(1) .bubble:nth-child(2)", "2", "#d97706", 3])
    wide.evaluate(MARK, [".phone:nth-child(2) .bubble", "3", "#16a34a", 3])
    wide.screenshot(path=OUT / "02-mock-chat.png", full_page=True)
    browser.close()

print("ok", file=sys.stderr)
