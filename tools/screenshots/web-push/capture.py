"""Скріншоти й перевірка Web Push наскрізь: справжня підписка Chrome і доставка через push service браузера.

Потрібні Chrome і доступ до інтернету; вікно браузера відкривається на екрані. Приклад 07-web-push має бути зібраний.
Запуск з кореня репозиторію:
  uv run --with playwright --with pillow python tools/screenshots/web-push/capture.py
"""
import importlib.util
import json
import os
import shutil
import subprocess
import sys
import tempfile
import time
import urllib.request
from pathlib import Path

from playwright.sync_api import sync_playwright

ROOT = Path(__file__).resolve().parents[3]
SAMPLE = ROOT / "samples/csharp/aspnet/notifications/07-web-push"
APP = SAMPLE / "NotificationsDemo"
API = "http://localhost:5120"
DOTNET = ["mise", "x", "dotnet@10.0.404", "--", "dotnet"]

spec = importlib.util.spec_from_file_location("capture", ROOT / "tools/screenshots/rabbitmq/capture.py")
ui = importlib.util.module_from_spec(spec)
sys.modules["capture"] = ui
spec.loader.exec_module(ui)
ui.OUT = ROOT / "public/images/csharp/aspnet/notifications/web-push"


def post(message):
    body = {"userId": 1, "type": "Замовлення", "message": message, "actionUrl": "/orders/42"}
    request = urllib.request.Request(f"{API}/notifications", method="POST", data=json.dumps(body).encode(),
                                     headers={"Content-Type": "application/json"})
    urllib.request.urlopen(request)


def open_browser(p, profile):
    context = p.chromium.launch_persistent_context(
        profile, channel="chrome", headless=False, viewport={"width": 1280, "height": 560}, device_scale_factor=2,
        # інакше автоматизований Chrome не підключається до push service
        ignore_default_args=["--disable-background-networking", "--disable-component-update", "--disable-sync"])
    context.grant_permissions(["notifications"], origin=API)
    return context


def main():
    ui.OUT.mkdir(parents=True, exist_ok=True)
    for file in APP.glob("notifications.db*"):
        file.unlink()
    output = subprocess.run(DOTNET + ["run", str(SAMPLE / "tools/vapid-keys.cs")], capture_output=True, text=True,
                            check=True, cwd=SAMPLE / "tools").stdout
    keys = dict(line.split() for line in output.splitlines() if line.startswith("Vapid:"))
    env = {**os.environ, "ASPNETCORE_ENVIRONMENT": "Development",
           "Vapid__PublicKey": keys["Vapid:PublicKey"], "Vapid__PrivateKey": keys["Vapid:PrivateKey"]}
    app = subprocess.Popen(DOTNET + ["bin/Debug/net10.0/NotificationsDemo.dll", "--urls", API], cwd=APP, env=env,
                           stdout=subprocess.DEVNULL)
    profile = tempfile.mkdtemp()
    try:
        time.sleep(7)
        with sync_playwright() as p:
            context = open_browser(p, profile)
            page = context.pages[0]
            page.goto(API)
            page.wait_for_timeout(3000)
            ui.mark(page, "#enable", "#status")
            ui.shot(page, "05-page-disabled")

            page.click("#enable")
            page.wait_for_selector("#status:text('Push увімкнено')", timeout=30000)

            # сторінку закрито, браузер працює
            other = context.new_page()
            page.close()
            post("Ваше замовлення відправлено")
            time.sleep(15)
            page = context.new_page()
            page.goto(API)
            page.wait_for_selector("#shown li", timeout=30000)
            page.wait_for_timeout(500)
            ui.mark(page, "#status", "#shown")
            ui.shot(page, "06-delivered")
            print("закрита сторінка:", page.locator("#shown li").all_inner_texts())

            # браузер закрито повністю
            context.close()
            post("Кур'єр уже в дорозі")
            time.sleep(10)
            context = open_browser(p, profile)
            page = context.pages[0]
            page.goto(API)
            for attempt in range(30):
                page.wait_for_timeout(3000)
                items = page.locator("#shown li").all_inner_texts()
                if any("Кур'єр" in item for item in items):
                    break
            print("після перезапуску браузера:", (attempt + 1) * 3, "с", items)
            page.click("#disable")
            page.wait_for_selector("#status:text('Push вимкнено')", timeout=30000)
            context.close()
    finally:
        app.terminate()
        app.wait()
        shutil.rmtree(profile, ignore_errors=True)
        for file in APP.glob("notifications.db*"):
            file.unlink()


if __name__ == "__main__":
    main()
