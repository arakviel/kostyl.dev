"""Скріншоти Grafana для лекції «Grafana: змінні, анотації та дашборди як код».

Потрібне запущене демо samples/aspnet/monitoring/08-grafana-dashboards на чистих томах
та кілька хвилин навантаження (dotnet run load.cs 20 1800).
Запуск: uv run --with playwright python tools/screencasts/monitoring-08-shots.py
"""
import subprocess
from pathlib import Path

from playwright.sync_api import sync_playwright

ROOT = Path(__file__).resolve().parents[2]
DEMO = ROOT / "samples/aspnet/monitoring/08-grafana-dashboards"
OUT = ROOT / "public/images/csharp/aspnet/monitoring/grafana-dashboards-advanced"
BASE = "http://localhost:3000"
OVERVIEW = f"{BASE}/d/shop-instances?from=now-5m&to=now"


def shot(page, name, wait=4000):
    page.wait_for_timeout(wait)
    page.screenshot(path=OUT / name)


OUT.mkdir(parents=True, exist_ok=True)
with sync_playwright() as playwright:
    browser = playwright.chromium.launch(channel="chrome")
    context = browser.new_context(viewport={"width": 1440, "height": 1000}, device_scale_factor=2)
    page = context.new_page()
    page.add_init_script("localStorage.setItem('grafana.navigation.docked', 'false')")

    page.goto(f"{BASE}/login")
    page.locator('input[name="user"]').fill("admin")
    page.locator('input[name="password"]').fill("admin")
    page.get_by_test_id("data-testid Login button").click()
    page.get_by_role("button", name="Skip").click()
    page.wait_for_timeout(3000)

    page.goto(OVERVIEW)
    shot(page, "03-overview.png", 7000)

    page.goto(f"{OVERVIEW}&var-instance=api2:9464")
    shot(page, "04-one-instance.png", 6000)

    page.goto(f"{OVERVIEW}&var-instance=api2:9464")
    page.get_by_text("/products", exact=True).last.wait_for()
    page.wait_for_timeout(2000)
    page.get_by_role("link", name="/products").first.click()
    shot(page, "05-route.png", 6000)

    subprocess.run(["sh", str(DEMO / "deploy-marker.sh"), "shop 1.1.0"], check=True)
    page.set_viewport_size({"width": 1440, "height": 640})
    page.goto(OVERVIEW)
    page.wait_for_timeout(15000)
    marker = page.locator('[data-testid="data-testid annotation-marker"]').first
    if marker.count():
        marker.hover()
    else:
        print("annotation marker not found")
    shot(page, "06-annotation.png", 1500)

    page.set_viewport_size({"width": 1440, "height": 860})
    page.goto(f"{OVERVIEW}&editPanel=2")
    page.wait_for_timeout(5000)
    page.get_by_role("button", name="Save", exact=True).first.click()
    page.wait_for_timeout(2000)
    page.get_by_text("Advanced options").click()
    page.get_by_test_id("data-testid radio-button-option classic").click(force=True)
    shot(page, "07-cannot-save.png", 2500)

    page.goto(f"{BASE}/dashboard/import")
    page.get_by_placeholder("Grafana.com dashboard URL or ID").fill("19924")
    page.get_by_role("button", name="Load", exact=True).locator("visible=true").first.click()
    page.wait_for_timeout(5000)
    page.get_by_role("combobox").last.click()
    page.wait_for_timeout(1000)
    page.keyboard.press("ArrowDown")
    page.keyboard.press("Enter")  # вибір у списку одразу відправляє форму
    page.wait_for_timeout(5000)
    page.set_viewport_size({"width": 1440, "height": 1000})
    page.goto(page.url.split("?")[0] + "?from=now-5m&to=now")
    shot(page, "08-imported.png", 7000)

    browser.close()
