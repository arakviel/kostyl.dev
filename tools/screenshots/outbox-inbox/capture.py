"""Досліди зі статті про Outbox та Inbox і скріншоти до них.

Потрібні чисті контейнери:
  docker run -d --name kd-rabbit --hostname rabbitmq -p 127.0.0.1:5690:5672 -p 127.0.0.1:15690:15672 rabbitmq:4-management
  docker run -d --name kd-pg -p 127.0.0.1:5691:5432 -e POSTGRES_PASSWORD=dev-only-password -e POSTGRES_DB=outbox postgres:18-alpine
Спершу зберіть samples/.../17-outbox-inbox (dotnet build), потім з кореня репозиторію:
  uv run --with playwright --with pillow python tools/screenshots/outbox-inbox/capture.py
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
SAMPLE = ROOT / "samples/csharp/aspnet/notifications/17-outbox-inbox"
OUT = ROOT / "public/images/csharp/aspnet/notifications/outbox-inbox"


def load(name, path):
    spec = importlib.util.spec_from_file_location(name, path)
    module = importlib.util.module_from_spec(spec)
    sys.modules[name] = module
    spec.loader.exec_module(module)
    return module


ui = load("capture", SHOTS / "rabbitmq/capture.py")
scalar = load("worker_capture", SHOTS / "rabbitmq-notification-worker/capture.py")
ui.OUT = OUT  # модуль worker перенаправляє спільні helpers на свій стенд, повертаємо свої значення
ui.UI = "http://127.0.0.1:15690"


def start(port, **settings):
    env = {**os.environ,
           "ConnectionStrings__Db": "Host=127.0.0.1;Port=5691;Database=outbox;Username=postgres;Password=dev-only-password",
           "ConnectionStrings__RabbitMq": "amqp://guest:guest@127.0.0.1:5690",
           **{key.replace("_", "__"): value for key, value in settings.items()}}
    process = subprocess.Popen(ui.DOTNET + ["bin/Debug/net10.0/OutboxDemo.dll", "--urls", f"http://localhost:{port}"],
                               cwd=SAMPLE, env=env, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
    for _ in range(60):
        time.sleep(0.5)
        try:
            call(port, "/stats")
            break
        except OSError:
            if process.poll() is not None:
                break
    return process


def stop(*processes):
    for process in processes:
        process.terminate()
        process.wait()


def call(port, path, body=None, method="GET"):
    request = urllib.request.Request(f"http://localhost:{port}{path}", method=method,
                                     data=json.dumps(body).encode() if body else None,
                                     headers={"Content-Type": "application/json"})
    with urllib.request.urlopen(request, timeout=30) as response:
        text = response.read().decode()
    return json.loads(text) if text else None


def rabbit(*args):
    return subprocess.run(["docker", "exec", "-u", "rabbitmq", "kd-rabbit", "rabbitmqctl", "-q", *args],
                          capture_output=True, text=True, check=True).stdout


def reset():
    subprocess.run(["docker", "exec", "kd-pg", "psql", "-U", "postgres", "-d", "outbox", "-c",
                    'TRUNCATE outbox, inbox, "Deliveries", "Notifications" RESTART IDENTITY'], capture_output=True)
    subprocess.run(["docker", "exec", "-u", "rabbitmq", "kd-rabbit", "rabbitmqctl", "-q", "purge_queue", "email"],
                   capture_output=True)


def stats(page, port, name, *fields):
    scalar.API = f"http://localhost:{port}"
    page.set_viewport_size({"width": 1280, "height": 700})
    page.goto("about:blank")
    page.goto(f"{scalar.API}/scalar/#tag/outboxdemo/GET/stats")  # Scalar домальовує операцію після переходу за якорем
    page.wait_for_timeout(4000)
    page.locator("button:has-text('(get /stats)')").first.click()
    page.wait_for_timeout(2000)
    page.locator("button:has-text('Send')").filter(visible=True).first.click()
    page.wait_for_timeout(2000)
    lines = [f".cm-content:has-text('pending') >> visible=true >> .cm-line:has-text('\"{f}\"')" for f in fields]
    scalar.view(page, name, "button:has-text('Send') >> visible=true", tuple(lines))
    print("   ", call(port, "/stats"))


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    with sync_playwright() as p:
        browser = p.chromium.launch(channel="chrome")
        page = browser.new_page(viewport={"width": 1280, "height": 700}, device_scale_factor=2)

        # Дослід 1: broker недоступний
        app = start(5090)
        reset()
        rabbit("stop_app")
        for i in (1, 2, 3):
            call(5090, "/notifications", {"email": f"user{i}@example.com", "message": "тест"}, "POST")
        time.sleep(5)
        stats(page, 5090, "05-stats-broker-down", "pending", "emails")
        rabbit("start_app")
        time.sleep(12)
        stats(page, 5090, "06-stats-recovered", "sent", "emails")
        stop(app)

        # Дослід 2: два relay з блокуванням і без
        for locking in ("true", "false"):
            reset()
            a = start(5091, Relay_Locking=locking, Consumer_Enabled="false")
            b = start(5092, Relay_Locking=locking, Consumer_Enabled="false")
            time.sleep(2)
            call(5091, "/seed/2000", method="POST")
            time.sleep(25)
            print("locking", locking, call(5091, "/stats"))
            stop(a, b)
            print(rabbit("list_queues", "name", "messages"))
            page.set_viewport_size({"width": 1280, "height": 800})
            page.goto(ui.UI)
            if page.locator("input[name=username]").count():
                page.fill("input[name=username]", "guest")
                page.fill("input[name=password]", "guest")
                page.click("input[type=submit]")
                page.wait_for_timeout(2000)
            ui.go(page, "#/queues", 8000)
            row = "#main table.list tbody tr:has(a:text-is('email'))"
            ui.mark(page, f"{row} td:nth-last-child(6)")
            ui.shot(page, "07-locking-on" if locking == "true" else "08-locking-off", bottom="#main table.list")

        # Дослід 3: падіння relay після publish
        for inbox, name in (("false", "09-crash-without-inbox"), ("true", "10-crash-with-inbox")):
            reset()
            consumer = start(5090, Relay_Enabled="false", Consumer_Inbox=inbox)
            call(5090, "/seed/5", method="POST")
            crashing = start(5091, Relay_CrashAfterPublish="true", Consumer_Enabled="false")
            crashing.wait(timeout=30)
            time.sleep(3)
            print("після падіння", call(5090, "/stats"))
            relay = start(5091, Consumer_Enabled="false")
            time.sleep(6)
            stats(page, 5090, name, "emails", "uniqueEmails")
            stop(relay, consumer)
        browser.close()


if __name__ == "__main__":
    main()
