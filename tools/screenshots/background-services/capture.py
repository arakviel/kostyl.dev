"""Скріншоти для статті про фонові сервіси: сторінка SSE і запит масової розсилки в Scalar.

Приклад 06-background-services/NotificationsDemo має бути зібраний. Запуск з кореня репозиторію:
  uv run --with playwright --with pillow python tools/screenshots/background-services/capture.py
"""
import importlib.util
import os
import subprocess
import sys
import time
from pathlib import Path

from playwright.sync_api import sync_playwright

ROOT = Path(__file__).resolve().parents[3]
SHOTS = ROOT / "tools/screenshots"
SAMPLE = ROOT / "samples/csharp/aspnet/notifications/06-background-services/NotificationsDemo"
API = "http://localhost:5110"


def load(name, path):
    spec = importlib.util.spec_from_file_location(name, path)
    module = importlib.util.module_from_spec(spec)
    sys.modules[name] = module
    spec.loader.exec_module(module)
    return module


ui = load("capture", SHOTS / "rabbitmq/capture.py")
scalar = load("worker_capture", SHOTS / "rabbitmq-notification-worker/capture.py")
ui.OUT = ROOT / "public/images/csharp/aspnet/notifications/background-services"


def main():
    ui.OUT.mkdir(parents=True, exist_ok=True)
    for file in SAMPLE.glob("notifications.db*"):
        file.unlink()
    env = {**os.environ, "ASPNETCORE_ENVIRONMENT": "Development", "Simulator__PeriodSeconds": "3"}
    app = subprocess.Popen(["mise", "x", "dotnet@10.0.404", "--", "dotnet", "bin/Debug/net10.0/NotificationsDemo.dll",
                            "--urls", API], cwd=SAMPLE, env=env, stdout=subprocess.DEVNULL)
    try:
        time.sleep(6)
        with sync_playwright() as p:
            browser = p.chromium.launch(channel="chrome")
            page = browser.new_page(viewport={"width": 1280, "height": 700}, device_scale_factor=2)
            page.goto(f"{API}/index.html")
            page.click("button:has-text('Підключитися')")
            page.wait_for_timeout(10000)
            ui.mark(page, "#badge", "#status", "#notifications > div")
            ui.shot(page, "05-simulator-sse")

            scalar.API = API
            page.set_viewport_size({"width": 1280, "height": 700})
            page.goto(f"{API}/scalar/")
            page.wait_for_timeout(4000)
            page.locator("button:has-text('(post /notifications/bulk-async)')").first.click()
            page.wait_for_timeout(2000)
            editor = page.locator(".cm-content").filter(visible=True).first
            editor.click()
            page.keyboard.press("Meta+A")
            page.keyboard.insert_text('{\n"userIds": [1, 2, 3, 4, 5],\n"type": "system",\n'
                                      '"message": "Завтра о 12:00 технічні роботи",\n"actionUrl": null\n}')
            page.locator("button:has-text('Send')").filter(visible=True).first.click()
            page.wait_for_timeout(2500)
            scalar.view(page, "06-bulk-accepted", ".cm-content >> visible=true", "button:has-text('Send') >> visible=true",
                        "text=202 Accepted >> visible=true",
                        ".cm-content:has-text('queued') >> visible=true >> .cm-line:has-text('queued')")
            browser.close()
    finally:
        app.terminate()
        app.wait()


if __name__ == "__main__":
    main()
