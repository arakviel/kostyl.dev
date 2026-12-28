"""Графіки Prometheus для лекції «PromQL».

Потрібне запущене демо samples/aspnet/monitoring/06-promql під навантаженням (dotnet run load.cs 20 1800),
яке працює кілька хвилин і в якому копію api2 хвилину-дві тому перезапустили.
Запуск: uv run --with playwright python tools/screencasts/monitoring-06-shots.py
"""
from pathlib import Path
from urllib.parse import quote

from playwright.sync_api import sync_playwright

OUT = Path(__file__).resolve().parents[2] / "public/images/csharp/aspnet/monitoring/promql"
BASE = "http://localhost:9090"

SHOTS = [
    ("05-reset-raw.png", "shop_orders_processed_total"),
    ("06-reset-rate.png", "rate(shop_orders_processed_total[1m])"),
    ("07-rps.png", 'sum by (http_route) (rate(http_server_request_duration_seconds_count{http_route!=""}[1m]))'),
    ("08-p95.png", 'histogram_quantile(0.95, sum by (le, instance) '
                   '(rate(http_server_request_duration_seconds_bucket{http_route="/products"}[1m])))'),
]

OUT.mkdir(parents=True, exist_ok=True)
with sync_playwright() as playwright:
    browser = playwright.chromium.launch(channel="chrome")
    page = browser.new_page(viewport={"width": 1200, "height": 860}, device_scale_factor=2, color_scheme="light")
    for name, expr in SHOTS:
        page.goto(f"{BASE}/query?g0.expr={quote(expr)}&g0.tab=graph&g0.range_input=10m")
        page.wait_for_timeout(3000)
        # до кінця графіка разом з легендою
        chart = page.locator(".uplot").first.bounding_box()
        page.screenshot(path=OUT / name, full_page=True,
                        clip={"x": 0, "y": 0, "width": 1200, "height": chart["y"] + chart["height"] + 24})
    browser.close()
