"""Скріншоти сторінок MockViber з номерними позначками.

Потрібні запущені MockViber (5151) і ViberNotifier (5150) з прикладу 08c-viber
та пройдені сценарії (samples/csharp/aspnet/notifications/08c-viber/scenarios.sh).
Запуск з кореня репозиторію:
  uv run --with playwright python tools/screenshots/viber-notifications/capture.py
"""
import importlib.util
import urllib.request
from pathlib import Path

from playwright.sync_api import sync_playwright

ROOT = Path(__file__).resolve().parents[3]
OUT = ROOT / "public/images/csharp/aspnet/notifications/viber-notifications"

spec = importlib.util.spec_from_file_location("rabbit", ROOT / "tools/screenshots/rabbitmq/capture.py")
rabbit = importlib.util.module_from_spec(spec)
spec.loader.exec_module(rabbit)
rabbit.OUT = OUT


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    with sync_playwright() as p:
        browser = p.chromium.launch(channel="chrome")
        page = browser.new_page(viewport={"width": 1000, "height": 760}, device_scale_factor=2)

        page.goto("http://localhost:5151/")
        rabbit.mark(page, ".panel > div:nth-child(1) code", ".panel > div:nth-child(2) code",
                    ".chat .bot:first-child .bubble", ".chat a.action")
        rabbit.shot(page, "02-bot-chat", bottom=".layout")

        # без автооновлення, інакше позначки зникнуть посеред знімка
        page.set_viewport_size({"width": 1280, "height": 760})
        html = urllib.request.urlopen("http://localhost:5151/business").read().decode()
        page.set_content(html.replace('<meta http-equiv="refresh" content="3">', ""))
        row = "tr:has-text('+380{}') td:nth-child({})"
        rabbit.mark(page, row.format("501234567", 5), row.format("671112203", 4),
                    row.format("501112203", 6) + " span")
        rabbit.shot(page, "03-business-messages", bottom="table")


if __name__ == "__main__":
    main()
