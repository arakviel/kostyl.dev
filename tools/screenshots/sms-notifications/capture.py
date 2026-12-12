"""Скріншот сторінки MockGateway з номерними позначками.

Потрібні запущені MockGateway (5141) і SmsNotifier (5140) з прикладу 08b-sms та кілька надісланих SMS.
Запуск з кореня репозиторію:
  uv run --with playwright python tools/screenshots/sms-notifications/capture.py
"""
import importlib.util
import urllib.request
from pathlib import Path

from playwright.sync_api import sync_playwright

ROOT = Path(__file__).resolve().parents[3]
OUT = ROOT / "public/images/csharp/aspnet/notifications/sms-notifications"

spec = importlib.util.spec_from_file_location("rabbit", ROOT / "tools/screenshots/rabbitmq/capture.py")
rabbit = importlib.util.module_from_spec(spec)
spec.loader.exec_module(rabbit)
rabbit.OUT = OUT


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    with sync_playwright() as p:
        browser = p.chromium.launch(channel="chrome")
        page = browser.new_page(viewport={"width": 1280, "height": 700}, device_scale_factor=2)
        # без автооновлення, інакше позначки зникнуть посеред знімка
        html = urllib.request.urlopen("http://localhost:5141/").read().decode()
        page.set_content(html.replace('<meta http-equiv="refresh" content="3">', ""))
        row = "tr:has-text('+380{}') td:nth-child({})"
        rabbit.mark(page, row.format("504444444", 2), row.format("504444444", 5),
                    row.format("933333333", 5), row.format("665555503", 6) + " span")
        rabbit.shot(page, "02-mock-inbox", bottom="table")


if __name__ == "__main__":
    main()
