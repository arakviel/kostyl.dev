"""Скріншоти для статті про Saga: стани процесу в Scalar і команда, що чекає на вимкнений сервіс.

Потрібні чистий kd-rabbit (UI на 15690) і kd-pg з порожньою базою saga; приклад 20-saga/MassTransitSaga зібраний.
Запуск з кореня репозиторію:
  uv run --with playwright --with pillow python tools/screenshots/saga/capture.py
"""
import importlib.util
import json
import os
import subprocess
import sys
import time
import urllib.request
from pathlib import Path

from playwright.sync_api import sync_playwright

ROOT = Path(__file__).resolve().parents[3]
SHOTS = ROOT / "tools/screenshots"
SAMPLE = ROOT / "samples/csharp/aspnet/notifications/20-saga/MassTransitSaga"
API = "http://localhost:5100"


def load(name, path):
    spec = importlib.util.spec_from_file_location(name, path)
    module = importlib.util.module_from_spec(spec)
    sys.modules[name] = module
    spec.loader.exec_module(module)
    return module


ui = load("capture", SHOTS / "rabbitmq/capture.py")
scalar = load("worker_capture", SHOTS / "rabbitmq-notification-worker/capture.py")
ui.OUT = ROOT / "public/images/csharp/aspnet/notifications/saga"
ui.UI = "http://127.0.0.1:15690"  # модуль worker перенаправляє helpers на свій стенд


def start(**settings):
    env = {**os.environ,
           "ConnectionStrings__Db": "Host=127.0.0.1;Port=5691;Database=saga;Username=postgres;Password=dev-only-password",
           "ConnectionStrings__RabbitMq": "amqp://guest:guest@127.0.0.1:5690",
           **{key.replace("_", "__"): value for key, value in settings.items()}}
    process = subprocess.Popen(ui.DOTNET + ["bin/Debug/net10.0/MassTransitSaga.dll", "--urls", API],
                               cwd=SAMPLE, env=env, stdout=subprocess.DEVNULL)
    time.sleep(12)
    return process


def buy(email, course, amount):
    request = urllib.request.Request(f"{API}/purchases", method="POST",
                                     data=json.dumps({"email": email, "course": course, "amount": amount}).encode(),
                                     headers={"Content-Type": "application/json"})
    return json.load(urllib.request.urlopen(request, timeout=30))["orderId"]


def state(page, order, name):
    scalar.API = API
    page.set_viewport_size({"width": 1280, "height": 700})
    page.goto("about:blank")
    page.goto(f"{API}/scalar/")
    page.wait_for_timeout(4000)
    page.locator("button:has-text('(get /purchases/{id})')").first.click()
    page.wait_for_timeout(2000)
    box = page.locator("input[aria-label='Include id in request']").bounding_box()
    page.mouse.click(box["x"] + 400, box["y"] + box["height"] / 2)
    page.keyboard.type(order)
    page.wait_for_timeout(300)
    page.locator("button:has-text('Send')").filter(visible=True).first.click()
    page.wait_for_timeout(2500)
    line = ".cm-content:has-text('currentState') >> visible=true >> .cm-line:has-text('\"{}\"')"
    scalar.view(page, name, "button:has-text('Send') >> visible=true", line.format("currentState"),
                line.format("failureReason"))


def main():
    ui.OUT.mkdir(parents=True, exist_ok=True)
    with sync_playwright() as p:
        browser = p.chromium.launch(channel="chrome")
        page = browser.new_page(viewport={"width": 1280, "height": 700}, device_scale_factor=2)
        app = start()
        try:
            done = buy("olena@example.com", "csharp", 1200)
            cancelled = buy("olena@example.com", "closed-course", 900)
            time.sleep(8)
            state(page, done, "02-completed")
            state(page, cancelled, "03-cancelled")
        finally:
            app.terminate()
            app.wait()

        app = start(Access_Enabled="false")
        try:
            waiting = buy("ivan@example.com", "aspnet", 1500)
            time.sleep(8)
            state(page, waiting, "04-awaiting-access")
            page.set_viewport_size({"width": 1280, "height": 800})
            page.goto(ui.UI)
            page.fill("input[name=username]", "guest")
            page.fill("input[name=password]", "guest")
            page.click("input[type=submit]")
            page.wait_for_timeout(2500)
            ui.go(page, "#/queues", 8000)
            row = "#main table.list tbody tr:has(a:text-is('grant-access'))"
            ui.mark(page, "#main a:text-is('purchase-state')", "#main a:text-is('grant-access')",
                    row + " td:nth-last-child(4)")
            ui.shot(page, "05-queue-waiting", bottom="#main table.list")
        finally:
            app.terminate()
            app.wait()
        browser.close()


if __name__ == "__main__":
    main()
