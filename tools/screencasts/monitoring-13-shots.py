"""Скріншоти Grafana для лекції «Весь стек моніторингу».

Потрібне демо samples/aspnet/monitoring/13-lgtm з навантаженням (dotnet run load.cs 5 1800).
Запуск:
  uv run --with playwright python tools/screencasts/monitoring-13-shots.py incident    # BANK_SLOW_ABOVE=3000, через 3 хв
  uv run --with playwright python tools/screencasts/monitoring-13-shots.py recovered   # вимкнено, ще через 3 хв
"""
import json
import sys
from pathlib import Path
from urllib.parse import quote

from playwright.sync_api import sync_playwright

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "public/images/csharp/aspnet/monitoring/lgtm-full-stack"
BASE = "http://localhost:3000"
PASSWORD = "demo-grafana-pass"  # з локального .env демо


def explore(uid, kind, query, since="now-5m"):
    panes = {"a": {"datasource": uid, "range": {"from": since, "to": "now"},
                   "queries": [{"refId": "A", "datasource": {"uid": uid, "type": kind}, **query}]}}
    return f"{BASE}/explore?schemaVersion=1&orgId=1&panes={quote(json.dumps(panes))}"


def shot(page, name, wait=5000):
    page.wait_for_timeout(wait)
    page.screenshot(path=OUT / name)


stage = sys.argv[1]
OUT.mkdir(parents=True, exist_ok=True)
with sync_playwright() as playwright:
    browser = playwright.chromium.launch(channel="chrome")
    context = browser.new_context(viewport={"width": 1600, "height": 1100}, device_scale_factor=2)
    page = context.new_page()
    page.add_init_script("localStorage.setItem('grafana.navigation.docked', 'false')")

    page.goto(f"{BASE}/login")
    page.locator('input[name="user"]').fill("admin")
    page.locator('input[name="password"]').fill(PASSWORD)
    page.get_by_test_id("data-testid Login button").click()
    page.wait_for_url(lambda url: "/login" not in url)
    page.wait_for_timeout(2000)

    if stage == "incident":
        page.goto(f"{BASE}/d/shop?from=now-6m&to=now")
        shot(page, "03-incident.png", 7000)

        page.set_viewport_size({"width": 1600, "height": 860})
        page.goto(explore("tempo", "tempo", {
            "queryType": "traceql", "limit": 20, "tableType": "spans",
            "query": '{ name = "call bank" && status = error } | select(span.payment.amount)'}, "now-3m"))
        shot(page, "04-amounts.png", 7000)

        page.goto(explore("loki", "loki", {
            "queryType": "range", "editorMode": "code",
            "expr": 'min by (service_name) (min_over_time({service_name="payment"} |= "Bank timeout" '
                    '| json amount="Amount" | unwrap amount [1m]))'}))
        shot(page, "05-min-amount.png", 7000)
    else:
        page.goto(f"{BASE}/d/shop?from=now-10m&to=now")
        shot(page, "06-recovered.png", 7000)

    browser.close()
