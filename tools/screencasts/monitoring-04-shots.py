"""Скріншоти вебінтерфейсу Prometheus для лекції «Prometheus: вступ».

Потрібне запущене демо samples/aspnet/monitoring/04-prometheus з трьома задачами (prometheus, node, pushgateway).
Скрипт сам зупиняє node та запускає його знову.
Запуск: uv run --with playwright python tools/screencasts/monitoring-04-shots.py
"""
import subprocess
import sys
from pathlib import Path

from playwright.sync_api import sync_playwright

ROOT = Path(__file__).resolve().parents[2]
DEMO = ROOT / "samples/aspnet/monitoring/04-prometheus"
OUT = ROOT / "public/images/csharp/aspnet/monitoring/prometheus-intro"
BASE = "http://localhost:9090"


def compose(*args):
    subprocess.run(["docker", "compose", *args], cwd=DEMO, check=True, capture_output=True)


def shot(page, path, name, height, wait=2500):
    page.set_viewport_size({"width": 1200, "height": height})
    page.goto(BASE + path)
    page.wait_for_timeout(wait)
    page.screenshot(path=OUT / name)


OUT.mkdir(parents=True, exist_ok=True)
with sync_playwright() as playwright:
    browser = playwright.chromium.launch(channel="chrome")
    page = browser.new_page(viewport={"width": 1200, "height": 700}, device_scale_factor=2, color_scheme="light")
    shot(page, "/targets", "05-targets.png", 760)
    shot(page, "/query?g0.expr=up&g0.tab=table", "06-query-up.png", 420)
    shot(page, "/query?g0.expr=prometheus_http_requests_total+%3E+0&g0.tab=table", "07-query-labels.png", 520)
    shot(page, "/query?g0.expr=go_goroutines&g0.tab=graph&g0.range_input=15m", "08-graph.png", 640)
    shot(page, "/tsdb-status", "09-tsdb-status.png", 900)
    compose("stop", "node")
    page.wait_for_timeout(12000)
    shot(page, "/targets", "10-target-down.png", 760)
    compose("start", "node")
    browser.close()
