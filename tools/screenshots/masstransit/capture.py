"""Скріншоти топології, яку MassTransit створює в RabbitMQ, і черги помилок.

Потрібні чистий kd-rabbit (UI на 15690) і kd-pg з базою masstransit; приклад 18-masstransit зібраний.
Запуск з кореня репозиторію:
  uv run --with playwright --with pillow python tools/screenshots/masstransit/capture.py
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
SAMPLE = ROOT / "samples/csharp/aspnet/notifications/18-masstransit"
API = "http://localhost:5095"

spec = importlib.util.spec_from_file_location("capture", ROOT / "tools/screenshots/rabbitmq/capture.py")
ui = importlib.util.module_from_spec(spec)
spec.loader.exec_module(ui)
ui.OUT = ROOT / "public/images/csharp/aspnet/notifications/masstransit"


def post(email):
    request = urllib.request.Request(f"{API}/notifications", method="POST",
                                     data=json.dumps({"email": email, "message": "тест"}).encode(),
                                     headers={"Content-Type": "application/json"})
    urllib.request.urlopen(request, timeout=30)


def main():
    ui.OUT.mkdir(parents=True, exist_ok=True)
    env = {**os.environ,
           "ConnectionStrings__Db": "Host=127.0.0.1;Port=5691;Database=masstransit;Username=postgres;Password=dev-only-password",
           "ConnectionStrings__RabbitMq": "amqp://guest:guest@127.0.0.1:5690"}
    app = subprocess.Popen(ui.DOTNET + ["bin/Debug/net10.0/MassTransitDemo.dll", "--urls", API],
                           cwd=SAMPLE, env=env, stdout=subprocess.DEVNULL)
    try:
        time.sleep(9)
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
            row = "#main table.list tbody tr:has(a:text-is('{}'))"

            ui.go(page, "#/exchanges", 4000)
            ui.mark(page, "#main a:text-is('Contracts:SendEmail')", "#main a:text-is('send-email')",
                    "#main a:text-is('MassTransit:Fault')")
            ui.shot(page, "03-exchanges", bottom="#main table.list")

            ui.go(page, "#/exchanges/%2F/Contracts%3ASendEmail", 3000)
            ui.expand(page, "Bindings")
            ui.mark(page, f"{ui.section('Bindings')} table.list")
            ui.shot(page, "04-message-exchange")

            ui.go(page, "#/queues", 8000)
            ui.mark(page, "#main a:text-is('send-email')", "#main a:text-is('send-email_error')",
                    row.format("send-email_error") + " td:nth-last-child(4)")
            ui.shot(page, "05-queues", bottom="#main table.list")

            ui.go(page, "#/queues/%2F/send-email_error", 3000)
            ui.expand(page, "Get messages")
            page.click("form[action='#/queues/get'] input[type=submit]")
            page.wait_for_timeout(1500)
            page.add_style_tag(content="#msg-wrapper pre { white-space: pre-wrap; word-break: break-all; max-width: 900px }"
                                       "#msg-wrapper pre.msg-payload { max-height: 330px; overflow: hidden }"
                                       "#msg-wrapper table table th, #msg-wrapper table table td { padding-top: 6px; padding-bottom: 6px }")
            # стек викликів займає пів екрана, а шляхи й ім'я комп'ютера читачеві не потрібні
            page.evaluate("""() => {
                const walker = document.createTreeWalker(document.querySelector('#msg-wrapper'), NodeFilter.SHOW_TEXT);
                const nodes = []; while (walker.nextNode()) nodes.push(walker.currentNode);
                for (const n of nodes) n.textContent = n.textContent
                    .replace(/Oleksandrs-MacBook-Pro/g, 'dev-machine').replace(/OleksandrsMacBookPro/g, 'devmachine');
                for (const row of document.querySelectorAll('#msg-wrapper tr'))
                    if (row.firstElementChild?.textContent.trim() === 'MT-Fault-StackTrace:')
                        row.lastElementChild.textContent = 'at MassTransitDemo.Consumers.SendEmailConsumer.Consume(…) …';
            }""")
            reason = "#msg-wrapper tr:has(> th:text-is('MT-Fault-Message:'))"
            ui.mark(page, reason, "#msg-wrapper tr:has(> th:text-is('MT-Fault-RetryCount:'))", "#msg-wrapper pre.msg-payload")
            top = page.evaluate("document.querySelector('#msg-wrapper').getBoundingClientRect().top + scrollY")
            ui.shot(page, "06-error-message", top=max(top - 10, 0))
            browser.close()
    finally:
        app.terminate()


if __name__ == "__main__":
    main()
