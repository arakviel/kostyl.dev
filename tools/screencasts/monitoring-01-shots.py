"""Скріншоти Grafana для лекції «Observability» з пронумерованими позначками.

Потрібні запущене демо samples/aspnet/monitoring/01-observability і кілька хвилин навантаження (load.cs).
Запуск: uv run --with playwright python tools/screencasts/monitoring-01-shots.py
"""
import json
import re
import urllib.parse
import urllib.request
from base64 import b64encode
from pathlib import Path

from playwright.sync_api import sync_playwright

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "public/images/csharp/aspnet/monitoring/observability-intro"
GRAFANA = "http://localhost:3000"

BADGE = """([box, n]) => {
  const add = (css, text) => {
    const node = document.createElement('div');
    node.className = 'shot-mark';
    node.textContent = text;
    node.style.cssText = 'position:fixed;z-index:999999;pointer-events:none;' + css;
    document.body.append(node);
  };
  add(`left:${box.x - 4}px;top:${box.y - 4}px;width:${box.width + 8}px;height:${box.height + 8}px;`
    + 'border:3px solid #DC2626;border-radius:8px;box-sizing:border-box', '');
  add(`left:${Math.max(4, box.x - 18)}px;top:${Math.max(4, box.y - 18)}px;width:32px;height:32px;border-radius:50%;`
    + 'background:#DC2626;color:#fff;font:700 18px/32px sans-serif;text-align:center', String(n));
}"""


def mark(page, locator, number):
    page.evaluate(BADGE, [locator.bounding_box(), number])


def explore(uid, query):
    panes = {"a": {"datasource": uid, "queries": [{"refId": "A", "datasource": {"uid": uid}, **query}],
                   "range": {"from": "now-15m", "to": "now"}}}
    return f"{GRAFANA}/explore?schemaVersion=1&orgId=1&panes={urllib.parse.quote(json.dumps(panes))}"


def failed_trace():
    query = urllib.parse.urlencode({"q": '{resource.service.name="shop" && status=error}', "limit": 1})
    request = urllib.request.Request(f"{GRAFANA}/api/datasources/proxy/uid/tempo/api/search?{query}",
                                     headers={"Authorization": "Basic " + b64encode(b"admin:admin").decode()})
    with urllib.request.urlopen(request) as response:
        return json.load(response)["traces"][0]["traceID"]


with sync_playwright() as playwright:
    browser = playwright.chromium.launch(channel="chrome")
    page = browser.new_page(viewport={"width": 1280, "height": 800}, device_scale_factor=2, locale="en-US")
    page.add_init_script("localStorage.setItem('grafana.navigation.docked','false')")
    page.goto(f"{GRAFANA}/login")
    page.get_by_label("Email or username").fill("admin")
    page.locator("input[name=password]").fill("admin")
    page.get_by_role("button", name="Log in").click()
    page.get_by_text("Skip", exact=True).click()
    page.wait_for_timeout(2000)

    page.goto(f"{GRAFANA}/d/shop?from=now-15m&to=now")
    page.wait_for_timeout(7000)
    for number in (1, 2, 3):
        mark(page, page.locator(f'[data-viz-panel-key="panel-{number}"]'), number)
    bottom = page.locator('[data-viz-panel-key="panel-1"]').bounding_box()
    page.screenshot(path=OUT / "05-dashboard.png",
                    clip={"x": 0, "y": 0, "width": 1280, "height": bottom["y"] + bottom["height"] + 16})

    # Висока сторінка, щоб поля запису й дерево span умістилися без прокручування.
    page.set_viewport_size({"width": 1440, "height": 1200})
    page.evaluate("localStorage.setItem('grafana.explore.logs.wrapLogMessage', 'false')")
    page.goto(explore("loki", {"expr": '{service_name="shop"} |= "failed"', "queryType": "range",
                               "editorMode": "code"}))
    page.wait_for_timeout(6000)
    page.get_by_text("Logs volume", exact=True).click()
    record = page.get_by_text("Checkout failed for customer").first
    record.click()
    link = page.get_by_role("link", name=re.compile("^Trace: ")).first
    link.wait_for()
    page.wait_for_timeout(3000)
    # після кліку список прокручується вбік, повертаємо на початок рядка
    page.evaluate("document.querySelectorAll('*').forEach(node => { if (node.scrollLeft) node.scrollLeft = 0; })")
    page.wait_for_timeout(1000)
    mark(page, page.locator(".monaco-editor").first, 1)
    details = page.get_by_text("Error details").first.bounding_box()
    last = page.get_by_text("exception_stacktrace", exact=True).last.bounding_box()
    button = link.bounding_box()
    page.evaluate(BADGE, [{"x": details["x"] - 16, "y": details["y"] - 12,
                           "width": button["x"] + button["width"] - details["x"] + 10,
                           "height": last["y"] + last["height"] - details["y"] + 24}, 2])
    mark(page, link, 3)
    bottom = last["y"] + last["height"] + 30
    page.screenshot(path=OUT / "06-log.png", clip={"x": 0, "y": 0, "width": 1440, "height": min(bottom, 1200)})

    page.set_viewport_size({"width": 1280, "height": 1600})
    page.goto(explore("tempo", {"queryType": "traceql", "query": failed_trace()}))
    page.wait_for_timeout(7000)
    heading = page.get_by_text(re.compile(r"/checkout \(")).first
    calls = page.get_by_role("switch", name=re.compile("^postgresql"))
    top = page.get_by_text("Related logs").first.bounding_box()["y"] - 20
    first, last = calls.nth(1).bounding_box(), calls.nth(7).bounding_box()
    head, row0 = heading.bounding_box(), calls.nth(0).bounding_box()
    page.evaluate(BADGE, [{"x": row0["x"] - 16, "y": head["y"] - 2, "width": row0["width"] + 16,
                           "height": head["height"] + 4}, 1])
    page.evaluate(BADGE, [{"x": first["x"], "y": first["y"], "width": first["width"],
                           "height": last["y"] + last["height"] - first["y"]}, 2])
    duration = page.get_by_text("Duration", exact=True).first.bounding_box()
    page.evaluate(BADGE, [{"x": duration["x"] - 24, "y": duration["y"] - 4, "width": duration["width"] + 58,
                           "height": duration["height"] + 8}, 3])
    page.screenshot(path=OUT / "07-trace.png",
                    clip={"x": 178, "y": top, "width": 1092, "height": last["y"] + last["height"] + 14 - top})

    page.evaluate("document.querySelectorAll('.shot-mark').forEach(node => node.remove())")
    calls.nth(3).click()
    page.wait_for_timeout(1500)
    text = page.get_by_text("db.query.text").first
    text.scroll_into_view_if_needed()
    row = text.locator("xpath=ancestor::tr[1]")
    mark(page, row, 1)
    start = calls.nth(3).bounding_box()["y"] - 8
    end = row.bounding_box()["y"] + 130
    page.screenshot(path=OUT / "08-span.png", clip={"x": 178, "y": start, "width": 1092, "height": end - start})
    browser.close()
