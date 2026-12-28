"""Скріншот дашборда навантаження для лекції про k6.

Потрібне демо samples/aspnet/monitoring/16-k6 після двох прогонів load.js: з пулом 5, потім 20.
Запуск: uv run --with playwright python tools/screencasts/monitoring-16-shots.py <from> <to>  (час у форматі 2026-12-27T03:26:37.000Z)
"""
import sys
from pathlib import Path

from playwright.sync_api import sync_playwright

OUT = Path(__file__).resolve().parents[2] / "public/images/csharp/aspnet/monitoring/k6-load-testing"
start, end = sys.argv[1:3] if len(sys.argv) > 2 else ("now-6m", "now")

with sync_playwright() as playwright:
    browser = playwright.chromium.launch(channel="chrome")
    context = browser.new_context(viewport={"width": 1400, "height": 990}, device_scale_factor=2)
    page = context.new_page()

    page.goto("http://localhost:3000/login")
    page.locator('input[name="user"]').fill("admin")
    page.locator('input[name="password"]').fill("admin")
    page.get_by_role("button", name="Log in").click()
    page.get_by_role("button", name="Skip").click()

    page.goto(f"http://localhost:3000/d/load?from={start}&to={end}&kiosk")
    page.wait_for_timeout(6000)
    page.screenshot(path=OUT / "03-before-after.png")
    browser.close()
