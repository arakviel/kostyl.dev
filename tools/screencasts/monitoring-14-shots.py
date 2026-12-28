"""Скріншоти Grafana та Mailpit для лекції «Сповіщення Grafana».

Потрібне демо samples/aspnet/monitoring/14-alerts з навантаженням і увімкненими несправностями:
  curl -X PUT localhost:5117/faults -H 'content-type: application/json' -d '{"errorRate":0.3,"delayMs":1500}'
(правила стають Firing приблизно через дві хвилини).
Запуск: uv run --with playwright python tools/screencasts/monitoring-14-shots.py
"""
from pathlib import Path

from playwright.sync_api import sync_playwright

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "public/images/csharp/aspnet/monitoring/grafana-alerts"
BASE = "http://localhost:3000"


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
    page.wait_for_timeout(2000)

    page.goto(f"{BASE}/alerting/list")
    page.wait_for_timeout(5000)
    page.get_by_text("shop", exact=True).first.click()
    shot(page, "03-rules.png", 4000)

    page.goto(f"{BASE}/alerting/grafana/high-error-rate/view")
    shot(page, "04-rule.png", 6000)

    page.goto(f"{BASE}/alerting/grafana/high-error-rate/view?tab=history")
    shot(page, "05-history.png", 6000)

    page.goto(f"{BASE}/alerting/routes")
    shot(page, "06-policies.png", 6000)

    page.goto(f"{BASE}/alerting/silence/new?alertmanager=grafana&matcher=alertname%3DSlowRequests")
    page.wait_for_timeout(4000)
    page.get_by_role("textbox", name="Comment").fill("Планові роботи з базою даних")
    shot(page, "07-silence.png", 3000)

    page.goto("http://localhost:8025")
    page.get_by_text("[FIRING:1] SlowRequests").first.click()
    shot(page, "08-email.png", 4000)

    browser.close()
