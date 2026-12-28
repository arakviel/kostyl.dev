"""Скріншоти GoAlert для лекції «Чергування та інциденти».

Потрібне демо samples/aspnet/monitoring/15-oncall після `sh setup.sh`, навантаження та зупинений магазин
(docker compose stop shop), щоб з'явився алерт і відбулася ескалація.
Запуск: uv run --with playwright python tools/screencasts/monitoring-15-shots.py
Скрипт сам підтверджує алерт, запускає магазин і чекає на автоматичне закриття.
"""
import re
import subprocess
from pathlib import Path

from playwright.sync_api import sync_playwright

ROOT = Path(__file__).resolve().parents[2]
DEMO = ROOT / "samples/aspnet/monitoring/15-oncall"
OUT = ROOT / "public/images/csharp/aspnet/monitoring/on-call"
BASE = "http://localhost:8081"


def shot(page, name, wait=2500):
    page.wait_for_timeout(wait)
    page.screenshot(path=OUT / name)


OUT.mkdir(parents=True, exist_ok=True)
with sync_playwright() as playwright:
    browser = playwright.chromium.launch(channel="chrome")
    context = browser.new_context(viewport={"width": 1400, "height": 860}, device_scale_factor=2)
    page = context.new_page()

    page.goto(BASE)
    page.locator('input[name="username"]').fill("admin")
    page.locator('input[name="password"]').fill("oncall-demo-pass")
    page.get_by_role("button", name=re.compile("login|sign in", re.I)).click()
    page.wait_for_timeout(3000)

    page.goto(f"{BASE}/schedules")
    page.get_by_text("Shop on-call").first.click()
    page.wait_for_timeout(3000)
    # Наступний місяць: у ньому видно, як чергування переходить від людини до людини.
    calendar = page.locator(".MuiCard-root", has=page.get_by_text("Override", exact=True)).last
    calendar.locator('button[data-cy="next"]').click()
    page.wait_for_timeout(5000)
    calendar.screenshot(path=OUT / "03-schedule.png")

    page.goto(f"{BASE}/escalation-policies")
    page.get_by_text("Shop escalation").first.click()
    shot(page, "04-escalation.png")

    page.goto(f"{BASE}/services")
    page.get_by_text("Shop API").first.click()
    shot(page, "05-service.png")

    page.goto(f"{BASE}/alerts?allServices=1&filter=all")
    page.get_by_text("Prometheus не може опитати").first.click()
    shot(page, "06-alert.png", 3500)

    page.get_by_role("button", name="Acknowledge").click()
    shot(page, "07-acknowledged.png", 3000)

    # Сервіс повертається: Grafana надсилає resolved, і GoAlert закриває алерт сам.
    subprocess.run(["docker", "compose", "start", "shop"], cwd=DEMO, check=True, capture_output=True)
    for _ in range(40):
        page.wait_for_timeout(5000)
        page.reload()
        page.wait_for_timeout(1500)
        if page.get_by_text("Closed via", exact=False).count():
            break
    shot(page, "08-closed.png", 2000)

    page.get_by_text("Event Log").scroll_into_view_if_needed()
    page.mouse.wheel(0, 600)
    shot(page, "09-event-log.png")

    browser.close()
