"""Скріншоти Prometheus для лекції «ASP.NET Core і Prometheus».

Потрібне запущене демо samples/aspnet/monitoring/05-aspnet-prometheus, яке кілька хвилин працювало під навантаженням
з коротким перевантаженням (dotnet run load.cs 60 40).
Запуск: uv run --with playwright python tools/screencasts/monitoring-05-shots.py
"""
from pathlib import Path
from urllib.parse import quote

from playwright.sync_api import sync_playwright

OUT = Path(__file__).resolve().parents[2] / "public/images/csharp/aspnet/monitoring/aspnet-prometheus"
BASE = "http://localhost:9090"


def query(expr, tab="table", extra=""):
    return f"/query?g0.expr={quote(expr)}&g0.tab={tab}{extra}"


SHOTS = [
    ("05-targets.png", "/targets", 330),
    ("06-orders.png", query("shop_orders_created_total"), 372),
    ("07-http.png", query("http_server_request_duration_seconds_count"), 478),
    ("08-queue.png", query("shop_queue_length", "graph", "&g0.range_input=5m"), 850),
]

OUT.mkdir(parents=True, exist_ok=True)
with sync_playwright() as playwright:
    browser = playwright.chromium.launch(channel="chrome")
    page = browser.new_page(viewport={"width": 1200, "height": 700}, device_scale_factor=2, color_scheme="light")
    for name, path, height in SHOTS:
        page.set_viewport_size({"width": 1200, "height": height})
        page.goto(BASE + path)
        page.wait_for_timeout(3000)
        page.screenshot(path=OUT / name)
    browser.close()
