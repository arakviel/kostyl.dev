"""Скріншоти черг Wolverine і повідомлення в dead letter queue.

Потрібні чистий kd-rabbit (UI на 15690) і kd-pg з порожньою базою wolverine; приклад 19-wolverine зібраний.
Запуск з кореня репозиторію:
  uv run --with playwright --with pillow python tools/screenshots/wolverine/capture.py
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
SAMPLE = ROOT / "samples/csharp/aspnet/notifications/19-wolverine"
API = "http://localhost:5097"

spec = importlib.util.spec_from_file_location("capture", ROOT / "tools/screenshots/rabbitmq/capture.py")
ui = importlib.util.module_from_spec(spec)
spec.loader.exec_module(ui)
ui.OUT = ROOT / "public/images/csharp/aspnet/notifications/wolverine"


def post(email):
    request = urllib.request.Request(f"{API}/notifications", method="POST",
                                     data=json.dumps({"email": email, "message": "тест"}).encode(),
                                     headers={"Content-Type": "application/json"})
    urllib.request.urlopen(request, timeout=30)


def main():
    ui.OUT.mkdir(parents=True, exist_ok=True)
    env = {**os.environ,
           "ConnectionStrings__Db": "Host=127.0.0.1;Port=5691;Database=wolverine;Username=postgres;Password=dev-only-password",
           "ConnectionStrings__RabbitMq": "amqp://guest:guest@127.0.0.1:5690"}
    app = subprocess.Popen(ui.DOTNET + ["bin/Debug/net10.0/WolverineDemo.dll", "--urls", API],
                           cwd=SAMPLE, env=env, stdout=subprocess.DEVNULL)
    try:
        time.sleep(15)
        post("olena@example.com")
        post("bad@fail.test")
        time.sleep(15)
        with sync_playwright() as p:
            browser = p.chromium.launch(channel="chrome")
            page = browser.new_page(viewport={"width": 1280, "height": 800}, device_scale_factor=2)
            page.goto(ui.UI)
            page.fill("input[name=username]", "guest")
            page.fill("input[name=password]", "guest")
            page.click("input[type=submit]")
            page.wait_for_timeout(2500)
            row = "#main table.list tbody tr:has(a:text-is('wolverine-dead-letter-queue'))"

            ui.go(page, "#/queues", 8000)
            ui.mark(page, "#main a:text-is('send-email')", "#main a:text-is('wolverine-dead-letter-queue')",
                    row + " td:nth-last-child(4)", "#main a[href*='wolverine.response']")
            ui.shot(page, "02-queues", bottom="#main table.list")

            ui.go(page, "#/queues/%2F/wolverine-dead-letter-queue", 3000)
            ui.expand(page, "Get messages")
            page.click("form[action='#/queues/get'] input[type=submit]")
            page.wait_for_timeout(1500)
            page.add_style_tag(content="#msg-wrapper pre { white-space: pre-wrap; word-break: break-all; max-width: 900px }"
                                       "#msg-wrapper table table th, #msg-wrapper table table td { padding-top: 6px; padding-bottom: 6px }")
            # стек викликів містить локальні шляхи і займає пів екрана
            page.evaluate("""() => { for (const row of document.querySelectorAll('#msg-wrapper tr'))
                    if (row.firstElementChild?.textContent.trim() === 'exception-stack:')
                        row.lastElementChild.textContent = 'at WolverineDemo.Handlers.SendEmailHandler.Handle(…) …'; }""")
            field = "#msg-wrapper tr:has(> th:text-is('{}:'))"
            ui.mark(page, field.format("attempts"), field.format("exception-message"),
                    field.format("original-destination"), "#msg-wrapper pre.msg-payload")
            top = page.evaluate("document.querySelector('#msg-wrapper').getBoundingClientRect().top + scrollY")
            ui.shot(page, "03-dead-letter", top=max(top - 10, 0))
            browser.close()
    finally:
        app.terminate()


if __name__ == "__main__":
    main()
