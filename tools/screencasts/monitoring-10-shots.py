"""Скріншоти Grafana Explore та інтерфейсу Alloy для лекції «Grafana Loki та Alloy».

Потрібне запущене демо samples/aspnet/monitoring/10-loki, виконаний orders.sh і кілька хвилин навантаження
(dotnet run load.cs 5 900).
Запуск: uv run --with playwright python tools/screencasts/monitoring-10-shots.py
"""
import json
from pathlib import Path
from urllib.parse import quote

from playwright.sync_api import sync_playwright

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "public/images/csharp/aspnet/monitoring/grafana-loki-alloy"
BASE = "http://localhost:3000"


def explore(expr, since="now-5m"):
    panes = {"a": {"datasource": "loki", "range": {"from": since, "to": "now"},
                   "queries": [{"refId": "A", "datasource": {"uid": "loki", "type": "loki"},
                                "expr": expr, "queryType": "range", "editorMode": "code"}]}}
    return f"{BASE}/explore?schemaVersion=1&orgId=1&panes={quote(json.dumps(panes))}"


def shot(page, name, wait=4000):
    page.wait_for_timeout(wait)
    page.screenshot(path=OUT / name)


OUT.mkdir(parents=True, exist_ok=True)
with sync_playwright() as playwright:
    browser = playwright.chromium.launch(channel="chrome")
    context = browser.new_context(viewport={"width": 1440, "height": 900}, device_scale_factor=2)
    page = context.new_page()
    page.add_init_script("localStorage.setItem('grafana.navigation.docked', 'false')")

    page.goto(f"{BASE}/login")
    page.locator('input[name="user"]').fill("admin")
    page.locator('input[name="password"]').fill("admin")
    page.get_by_test_id("data-testid Login button").click()
    page.get_by_role("button", name="Skip").click()
    page.wait_for_timeout(3000)

    page.goto(explore('{service_name="api"}'))
    shot(page, "03-stream.png", 6000)

    page.goto(explore('{service_name="api"} | correlation_id="demo-declined"', "now-30m"))
    shot(page, "04-correlation.png", 6000)

    page.goto(explore('{service_name="api"} | json | Total > 5000 | line_format "{{.OrderId}}  {{.Total}}  {{._m}}"'))
    shot(page, "05-json-filter.png", 6000)

    page.goto(explore('sum by (level) (count_over_time({service_name="api"}[30s]))'))
    page.set_viewport_size({"width": 1440, "height": 760})
    shot(page, "06-metric.png", 6000)

    page.set_viewport_size({"width": 1440, "height": 760})
    page.goto("http://localhost:12345/graph")
    shot(page, "07-alloy.png", 5000)

    browser.close()
