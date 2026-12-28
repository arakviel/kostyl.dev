"""Скріншоти Grafana для лекції «Grafana Tempo».

Потрібне запущене демо samples/aspnet/monitoring/12-tempo і кілька хвилин навантаження (dotnet run load.cs 3 900).
Запуск: uv run --with playwright python tools/screencasts/monitoring-12-shots.py
"""
import json
import time
from pathlib import Path
from urllib.parse import quote, urlencode
from urllib.request import urlopen

from playwright.sync_api import sync_playwright

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "public/images/csharp/aspnet/monitoring/grafana-tempo"
BASE = "http://localhost:3000"


def explore(uid, kind, query, since="now-5m"):
    panes = {"a": {"datasource": uid, "range": {"from": since, "to": "now"},
                   "queries": [{"refId": "A", "datasource": {"uid": uid, "type": kind}, **query}]}}
    return f"{BASE}/explore?schemaVersion=1&orgId=1&panes={quote(json.dumps(panes))}"


def find_trace(traceql):
    now = int(time.time())
    query = urlencode({"q": traceql, "limit": 1, "start": now - 600, "end": now - 15})
    with urlopen(f"http://localhost:3200/api/search?{query}") as response:
        return json.load(response)["traces"][0]["traceID"]


def shot(page, name, wait=4000):
    page.wait_for_timeout(wait)
    page.screenshot(path=OUT / name)


OUT.mkdir(parents=True, exist_ok=True)
with sync_playwright() as playwright:
    browser = playwright.chromium.launch(channel="chrome")
    context = browser.new_context(viewport={"width": 1600, "height": 860}, device_scale_factor=2)
    page = context.new_page()
    page.add_init_script("localStorage.setItem('grafana.navigation.docked', 'false')")

    page.goto(f"{BASE}/login")
    page.locator('input[name="user"]').fill("admin")
    page.locator('input[name="password"]').fill("admin")
    page.get_by_test_id("data-testid Login button").click()
    page.get_by_role("button", name="Skip").click()
    page.wait_for_timeout(3000)

    page.goto(explore("tempo", "tempo", {"queryType": "traceql", "query": "{ status = error }", "limit": 20}))
    shot(page, "03-search.png", 6000)

    page.set_viewport_size({"width": 1600, "height": 1100})
    failed = find_trace('{ name = "call bank" && status = error }')
    page.goto(explore("tempo", "tempo", {"queryType": "traceql", "query": failed}, "now-15m"))
    page.wait_for_timeout(5000)
    page.get_by_text("Filters", exact=True).first.scroll_into_view_if_needed()
    page.get_by_role("heading", name="Trace").or_(page.get_by_text("Trace ID")).first.evaluate("e => e.scrollIntoView({block: 'center'})")
    page.mouse.move(800, 700)
    page.mouse.wheel(0, 200)
    shot(page, "04-trace.png", 1500)
    page.set_viewport_size({"width": 1600, "height": 860})

    page.get_by_text("POST /charge").first.click()
    page.wait_for_timeout(1500)
    page.get_by_text("Related logs").last.click()
    shot(page, "05-span-to-logs.png", 6000)

    page.goto(explore("loki", "loki", {"queryType": "range", "editorMode": "code",
                                       "expr": '{service_name="shop"} |= "declined" |= "Order " | json message="[\\"@m\\"]" '
                                               '| keep message, trace_id, service_name | line_format "{{.message}}"'}))
    page.wait_for_timeout(5000)
    page.get_by_test_id("data-testid Log line menu button").first.click()
    page.get_by_role("menuitem", name="Show log details").click()
    shot(page, "06-log-to-trace.png", 3000)

    page.goto(explore("tempo", "tempo", {"queryType": "serviceMap"}))
    page.set_viewport_size({"width": 1600, "height": 1100})
    page.wait_for_timeout(8000)
    page.mouse.move(800, 700)
    page.mouse.wheel(0, 700)
    shot(page, "07-service-graph.png", 2000)
    page.set_viewport_size({"width": 1600, "height": 860})

    page.goto(explore("prometheus", "prometheus", {
        "range": True, "editorMode": "code", "exemplar": True,
        "expr": 'histogram_quantile(0.95, sum by (le) (rate(traces_spanmetrics_latency_bucket{service="shop", span_name="POST /orders"}[1m])))'}))
    page.wait_for_timeout(7000)
    markers = page.get_by_test_id("data-testid Exemplar marker")
    markers.nth(markers.count() // 2).hover(force=True)
    shot(page, "08-exemplars.png", 1500)

    browser.close()
