"""Скріншоти flame graph для лекції про Pyroscope.

Потрібне демо samples/aspnet/monitoring/17-pyroscope, що попрацювало кілька хвилин.
Запуск:
  uv run --with playwright python tools/screencasts/monitoring-17-shots.py before
  # FIXED=true docker compose up -d shop, зачекати 4 хвилини; далі час увімкнення (date +%s):
  uv run --with playwright python tools/screencasts/monitoring-17-shots.py diff <час>
"""
import json
import sys
import time
import urllib.parse
from pathlib import Path

from playwright.sync_api import sync_playwright

OUT = Path(__file__).resolve().parents[2] / "public/images/csharp/aspnet/monitoring/pyroscope-profiling"
BASE = "http://localhost:3000"
PYROSCOPE = "http://localhost:4040"
CPU = "process_cpu:cpu:nanoseconds:cpu:nanoseconds"
INUSE = "memory:inuse_space:bytes:space:bytes"


def explore(datasource, query, start="now-10m"):
    panes = {"a": {"datasource": datasource, "queries": [query], "range": {"from": start, "to": "now"}}}
    return f"{BASE}/explore?schemaVersion=1&orgId=1&panes={urllib.parse.quote(json.dumps(panes))}"


def profile(profile_type, start="now-10m"):
    return explore("pyroscope", {
        "refId": "A", "datasource": {"type": "grafana-pyroscope-datasource", "uid": "pyroscope"},
        "profileTypeId": profile_type, "labelSelector": '{service_name="shop"}', "queryType": "profile", "groupBy": [],
    }, start)


with sync_playwright() as playwright:
    browser = playwright.chromium.launch(channel="chrome")
    context = browser.new_context(viewport={"width": 1600, "height": 900}, device_scale_factor=2)
    context.add_init_script("localStorage.setItem('grafana.navigation.docked','false')")
    page = context.new_page()

    page.goto(f"{BASE}/login")
    page.locator('input[name="user"]').fill("admin")
    page.locator('input[name="password"]').fill("admin")
    page.get_by_role("button", name="Log in").click()
    page.get_by_role("button", name="Skip").click()

    if sys.argv[1:2] == ["diff"]:
        # Порівняння двох відрізків: три хвилини до виправлення та останні три хвилини.
        fix, now = int(sys.argv[2]), int(time.time())
        before, after = (fix - 200, fix - 5), (now - 200, now)
        page.set_viewport_size({"width": 1600, "height": 960})
        page.goto(f"{BASE}/a/grafana-pyroscope-app/explore?" + urllib.parse.urlencode({
            "explorationType": "diff-flame-graph", "var-dataSource": "pyroscope", "var-serviceName": "shop",
            "var-profileMetricId": CPU, "from": (before[0] - 30) * 1000, "to": after[1] * 1000,
            "diffFrom": before[0] * 1000, "diffTo": before[1] * 1000,
            "diffFrom-2": after[0] * 1000, "diffTo-2": after[1] * 1000,
        }))
        page.wait_for_timeout(10000)
        # Лишаємо самий flame graph, без таблиці: вона тут лише заважає.
        page.get_by_text("Single", exact=True).click(force=True)
        page.wait_for_timeout(1500)
        page.get_by_text("Flame Graph", exact=True).last.click(force=True)
        page.wait_for_timeout(3000)
        page.screenshot(path=OUT / "06-diff.png")
        browser.close()
        sys.exit()

    page.goto(profile(CPU))
    page.wait_for_timeout(7000)
    page.screenshot(path=OUT / "03-cpu.png")

    # Жива пам'ять за останні дві хвилини: тут витік уже переважає тимчасові об'єкти.
    page.goto(profile(INUSE, "now-2m"))
    page.wait_for_timeout(7000)
    page.screenshot(path=OUT / "04-inuse.png")

    # Траса одного запиту /report: від span переходимо до профілю саме цього запиту.
    # Беремо запит, під який потрапило найбільше семплів.
    now = int(time.time())
    found = page.request.get(f"{BASE}/api/datasources/proxy/uid/tempo/api/search", params={
        "q": '{ name = "GET /report" } | select(span.pyroscope.profile.id)',
        "limit": "60", "start": str(now - 300), "end": str(now - 40)}).json()
    spans = [(trace["traceID"], attribute["value"]["stringValue"])
             for trace in found["traces"] for span_set in trace["spanSets"] for span in span_set["spans"]
             for attribute in span["attributes"] if attribute["key"] == "pyroscope.profile.id"]

    def samples(span_id):
        answer = page.request.post(f"{PYROSCOPE}/querier.v1.QuerierService/SelectMergeSpanProfile", data={
            "profileTypeID": CPU, "labelSelector": '{service_name="shop"}', "spanSelector": [span_id],
            "start": (now - 600) * 1000, "end": now * 1000}).json()
        return int(answer.get("flamegraph", {}).get("total", 0))

    trace_id = max(spans, key=lambda pair: samples(pair[1]))[0]
    page.goto(explore("tempo", {
        "refId": "A", "datasource": {"type": "tempo", "uid": "tempo"}, "queryType": "traceql", "query": trace_id,
    }))
    page.wait_for_timeout(5000)
    page.get_by_role("switch", name="GET /report").first.click()
    page.wait_for_timeout(6000)
    page.get_by_role("link", name="Profiles for this span").or_(
        page.get_by_role("button", name="Profiles for this span")).first.click()
    page.wait_for_timeout(8000)
    page.get_by_role("button", name="Close").first.click()
    page.wait_for_timeout(5000)
    page.screenshot(path=OUT / "05-span.png")
    browser.close()
