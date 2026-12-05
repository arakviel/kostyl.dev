"""Скріншоти для статті про окремий worker: запити в Scalar і стан broker.

Запуск з кореня репозиторію (стенд створюється з нуля):
  cd samples/csharp/aspnet/notifications/16-rabbitmq-notification-worker
  RABBITMQ_UI_PORT=15691 docker compose down -v && RABBITMQ_UI_PORT=15691 docker compose up -d --build --scale worker=3
  cd - && uv run --with playwright --with pillow python tools/screenshots/rabbitmq-notification-worker/capture.py
"""
import json
import os
import subprocess
import sys
import time
import urllib.request
from pathlib import Path

from PIL import Image, ImageDraw, ImageFont
from playwright.sync_api import sync_playwright

HERE = Path(__file__).resolve()
ROOT = HERE.parents[3]
sys.path.insert(0, str(HERE.parents[1] / "rabbitmq"))
import capture as ui  # noqa: E402  спільні mark / shot / expand / section

ui.OUT = ROOT / "public/images/csharp/aspnet/notifications/rabbitmq-notification-worker"
ui.UI = "http://127.0.0.1:15691"
SAMPLES = ROOT / "samples/csharp/aspnet/notifications/16-rabbitmq-notification-worker"
API = "http://localhost:5080"
ENV = {**os.environ, "RABBITMQ_UI_PORT": "15691"}


def compose(*args):
    subprocess.run(["docker", "compose", *args], cwd=SAMPLES, env=ENV, check=True, capture_output=True)


def post(email):
    request = urllib.request.Request(f"{API}/notifications", method="POST",
                                     data=json.dumps({"email": email, "message": "Ваше замовлення відправлено"}).encode(),
                                     headers={"Content-Type": "application/json"})
    return json.load(urllib.request.urlopen(request))["id"]


def view(page, name, *selectors):
    """Модальне вікно Scalar лежить у верхньому шарі, тому позначки малюються на готовому PNG."""
    page.wait_for_timeout(300)
    def box_of(selector):  # кортеж селекторів — одна рамка навколо кількох елементів
        parts = [page.locator(s).first.bounding_box() for s in ([selector] if isinstance(selector, str) else selector)]
        x, y = min(b["x"] for b in parts), min(b["y"] for b in parts)
        return {"x": x, "y": y, "width": max(b["x"] + b["width"] for b in parts) - x,
                "height": max(b["y"] + b["height"] for b in parts) - y}

    boxes = [box_of(s) for s in selectors]
    path = ui.OUT / f"{name}.png"
    page.screenshot(path=str(path))
    image = Image.open(path).convert("RGB")
    draw = ImageDraw.Draw(image)
    font = ImageFont.load_default(30)
    for i, box in enumerate(boxes):
        color = ui.COLORS[i]
        x0, y0 = (box["x"] - 5) * 2, (box["y"] - 5) * 2
        x1, y1 = (box["x"] + box["width"] + 5) * 2, (box["y"] + box["height"] + 5) * 2
        draw.rounded_rectangle((x0, y0, x1, y1), radius=14, outline=color, width=6)
        cx, cy = min(x1, image.width - 28), max(y0, 28)
        draw.ellipse((cx - 26, cy - 26, cx + 26, cy + 26), fill=color)
        draw.text((cx, cy), str(i + 1), fill="white", font=font, anchor="mm")
    image.save(path)
    print(name)


def open_client(page, index):
    page.goto(f"{API}/scalar/")
    page.reload()
    page.wait_for_timeout(3500)
    page.locator("button:has-text('Test Request')").nth(index).click()
    page.wait_for_timeout(2000)


def get_notification(page, number, name):
    open_client(page, 1)
    box = page.locator("input[aria-label='Include id in request']").bounding_box()
    page.mouse.click(box["x"] + 400, box["y"] + box["height"] / 2)
    page.keyboard.type(str(number))
    page.wait_for_timeout(300)
    page.locator("button:has-text('Send')").filter(visible=True).first.click()
    page.wait_for_timeout(2500)
    view(page, name, "button:has-text('Send') >> visible=true", ".cm-content:has-text('emailSentAt') >> visible=true >> .cm-line:has-text('emailSentAt')")


def main():
    ui.OUT.mkdir(parents=True, exist_ok=True)
    with sync_playwright() as p:
        browser = p.chromium.launch(channel="chrome")
        page = browser.new_page(viewport={"width": 1280, "height": 760}, device_scale_factor=2)

        open_client(page, 0)
        editor = page.locator(".cm-content").filter(visible=True).first
        editor.click()
        page.keyboard.press("Meta+A")
        page.keyboard.insert_text('{\n"email": "olena@example.com",\n"message": "Ваше замовлення відправлено"\n}')
        page.locator("button:has-text('Send')").filter(visible=True).first.click()
        page.wait_for_timeout(2500)
        view(page, "05-scalar-post", ".cm-content >> visible=true", "button:has-text('Send') >> visible=true",
             "text=202 Accepted >> visible=true")

        page.set_viewport_size({"width": 1280, "height": 800})
        page.goto(ui.UI)
        page.fill("input[name=username]", "app")
        page.fill("input[name=password]", "dev-only-password")
        page.click("input[type=submit]")
        page.wait_for_timeout(2500)

        ui.go(page, "#/exchanges/%2F/notifications", 3000)
        ui.expand(page, "Bindings")
        ui.mark(page, f"{ui.section('Bindings')} table.list")
        ui.shot(page, "06-binding")

        ui.go(page, "#/connections", 7000)
        ui.mark(page, "#main table.list tbody")
        ui.shot(page, "07-connections", bottom="#main table.list")

        ui.go(page, "#/queues/%2F/email", 7000)
        ui.expand(page, "Consumers")
        ui.mark(page, f"{ui.section('Consumers')} table.list")
        ui.shot(page, "08-consumers")

        compose("stop", "worker")
        waiting = [post(f"user{i}@example.com") for i in (1, 2, 3)][0]
        time.sleep(8)
        row = "#main table.list tbody tr:has(a:text-is('email'))"
        ui.go(page, "#/queues", 7000)
        ui.mark(page, "#main a:text-is('email')", f"{row} td:nth-last-child(6)", "#main table.list tbody tr:has(a[href*='amq.gen'])")
        ui.shot(page, "09-queue-waiting", bottom="#main table.list")
        page.set_viewport_size({"width": 1280, "height": 760})
        get_notification(page, waiting, "10-scalar-pending")

        compose("start", "worker")
        time.sleep(10)
        get_notification(page, waiting, "11-scalar-sent")

        post("bad@fail.test")
        time.sleep(10)
        page.set_viewport_size({"width": 1280, "height": 800})
        ui.go(page, "#/queues/%2F/email.dead", 7000)
        ui.expand(page, "Get messages")
        page.click("form[action='#/queues/get'] input[type=submit]")
        page.wait_for_timeout(1500)
        page.add_style_tag(content="pre.msg-payload { white-space: pre-wrap; word-break: break-all; max-width: 900px }")
        ui.mark(page, "#msg-wrapper table.facts", "#msg-wrapper pre.msg-payload")
        top = page.evaluate("document.querySelector('form[action=\"#/queues/get\"]').getBoundingClientRect().top + scrollY") - 60
        ui.shot(page, "12-dead-letter", top=max(top, 0))
        browser.close()


if __name__ == "__main__":
    main()
