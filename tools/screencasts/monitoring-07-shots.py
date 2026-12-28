"""Скріншоти Grafana для лекції «Grafana: перший дашборд».

Потрібне запущене демо samples/aspnet/monitoring/07-grafana на чистому томі Grafana
та кілька хвилин навантаження (dotnet run load.cs 20 1800).
Запуск: uv run --with playwright python tools/screencasts/monitoring-07-shots.py
"""
import json
from pathlib import Path
from urllib.parse import quote

from playwright.sync_api import sync_playwright

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "public/images/csharp/aspnet/monitoring/grafana-setup"
BASE = "http://localhost:3000"
QUERY = 'sum by (http_route) (rate(http_server_request_duration_seconds_count{http_route!=""}[1m]))'
P95 = ('histogram_quantile(0.95, sum by (le, http_route) '
       '(rate(http_server_request_duration_seconds_bucket{http_route!=""}[1m])))')


def shot(page, name, wait=2500):
    page.wait_for_timeout(wait)
    page.screenshot(path=OUT / name)


OUT.mkdir(parents=True, exist_ok=True)
with sync_playwright() as playwright:
    browser = playwright.chromium.launch(channel="chrome")
    context = browser.new_context(viewport={"width": 1440, "height": 860}, device_scale_factor=2)
    page = context.new_page()

    page.goto(f"{BASE}/login")
    page.locator('input[name="user"]').fill("admin")
    page.locator('input[name="password"]').fill("admin")
    page.get_by_test_id("data-testid Login button").click()
    page.get_by_role("button", name="Skip").click()
    page.wait_for_timeout(3000)

    page.goto(f"{BASE}/connections/datasources")
    page.set_viewport_size({"width": 1440, "height": 420})
    shot(page, "03-datasources.png", 4000)

    page.set_viewport_size({"width": 1440, "height": 860})
    page.goto(f"{BASE}/dashboard/new?from=now-15m&to=now")
    page.wait_for_timeout(4000)
    box = page.get_by_text("Drag or click to add a panel").bounding_box()
    page.mouse.click(box["x"] + 56, box["y"] + 42)
    shot(page, "04-new-panel.png")
    page.get_by_role("button", name="Configure visualization").click()
    page.wait_for_timeout(3000)
    page.get_by_test_id("data-testid radio-button-option code").click()
    page.wait_for_timeout(2000)
    page.locator(".monaco-editor").first.click()
    page.keyboard.type(QUERY, delay=5)
    page.keyboard.press("Escape")
    page.get_by_role("button", name="Run queries").click()
    page.wait_for_timeout(2000)
    page.get_by_text("All visualizations", exact=True).click()
    shot(page, "05-visualizations.png")
    page.get_by_text("Time series", exact=True).first.click()
    page.wait_for_timeout(1500)
    title = page.locator('input[value="New panel"]').element_handle()  # після fill селектор уже не збігатиметься
    title.fill("Запити за секунду")
    title.press("Tab")
    shot(page, "06-panel-editor.png")

    # одиниця виміру живе в розділі Standard options правої панелі
    unit = page.locator('[data-testid*="Standard options Unit"]').first
    unit.scroll_into_view_if_needed()
    unit.locator("input").first.click()
    page.keyboard.type("requests/sec", delay=30)
    shot(page, "07-unit.png", 1500)

    dashboard = json.loads((ROOT / "samples/aspnet/monitoring/07-grafana/grafana/shop-api.json").read_text())
    page.request.post(f"{BASE}/api/dashboards/db", data={"dashboard": dict(dashboard, id=None), "overwrite": True})
    page.goto(f"{BASE}/d/shop-api?from=now-5m&to=now")
    shot(page, "08-dashboard.png", 7000)

    panes = {"a": {"datasource": "prometheus", "range": {"from": "now-5m", "to": "now"},
                   "queries": [{"refId": "A", "datasource": {"type": "prometheus", "uid": "prometheus"},
                                "editorMode": "code", "range": True, "expr": P95}]}}
    page.goto(f"{BASE}/explore?schemaVersion=1&panes={quote(json.dumps(panes))}")
    shot(page, "09-explore.png", 6000)
    browser.close()
