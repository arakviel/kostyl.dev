"""Скріншоти переглядача трас для лекції «Розподілене трасування з OpenTelemetry».

Потрібне запущене демо samples/aspnet/monitoring/11-tracing і кілька запусків orders.sh.
Запуск: uv run --with playwright python tools/screencasts/monitoring-11-shots.py
"""
from pathlib import Path

from playwright.sync_api import sync_playwright

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "public/images/csharp/aspnet/monitoring/opentelemetry-tracing"
BASE = "http://localhost:18888"


def shot(page, name, wait=2500):
    page.wait_for_timeout(wait)
    page.screenshot(path=OUT / name)


def open_trace(page, duration):
    """Відкриває останню в списку трасу, у рядку якої є заданий фрагмент тривалості."""
    page.goto(f"{BASE}/traces")
    page.wait_for_timeout(3000)
    page.locator("tr", has_text=duration).last.get_by_text("shop: POST /orders").click()
    page.wait_for_timeout(2000)


OUT.mkdir(parents=True, exist_ok=True)
with sync_playwright() as playwright:
    browser = playwright.chromium.launch(channel="chrome")
    context = browser.new_context(viewport={"width": 1440, "height": 760}, color_scheme="light", device_scale_factor=2)
    page = context.new_page()

    page.goto(f"{BASE}/traces")
    page.wait_for_timeout(4000)
    close = page.get_by_role("button", name="Close")  # банер про вхід без пароля
    if close.count():
        close.first.click()
    shot(page, "03-traces.png")

    page.locator("tr.fluent-data-grid-row:not(.trace-row-error)", has_text="payment (2)").last.get_by_text("shop: POST /orders").click()
    page.set_viewport_size({"width": 1440, "height": 600})
    shot(page, "04-trace-ok.png")

    page.set_viewport_size({"width": 1440, "height": 760})
    open_trace(page, "1.5")
    page.set_viewport_size({"width": 1440, "height": 560})
    shot(page, "05-trace-timeout.png")

    page.get_by_text("call bank").first.click()
    page.set_viewport_size({"width": 1440, "height": 900})
    shot(page, "06-span-details.png")

    browser.close()
