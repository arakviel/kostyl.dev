"""Скріншоти RabbitMQ Management UI з номерними позначками.

Потрібен чистий broker, наприклад:
  docker run -d --name kd-rabbit --hostname rabbitmq -p 127.0.0.1:5690:5672 -p 127.0.0.1:15690:15672 rabbitmq:4-management
Запуск з кореня репозиторію:
  uv run --with playwright python tools/screenshots/rabbitmq/capture.py
"""
import os
import signal
import subprocess
import time
from pathlib import Path

from playwright.sync_api import sync_playwright

ROOT = Path(__file__).resolve().parents[3]
OUT = ROOT / "public/images/csharp/aspnet/notifications/rabbitmq"
SAMPLES = ROOT / "samples/csharp/aspnet/notifications/15-rabbitmq"
UI = os.environ.get("RABBITMQ_UI", "http://127.0.0.1:15690")
ENV = {**os.environ, "RABBITMQ_URL": os.environ.get("RABBITMQ_URL", "amqp://guest:guest@127.0.0.1:5690")}
DOTNET = ["mise", "x", "dotnet@10.0.404", "--", "dotnet"]
COLORS = ["#dc2626", "#2563eb", "#16a34a", "#d97706", "#7c3aed", "#0891b2"]

MARK_JS = """([el, n, color]) => {
  const r = el.getBoundingClientRect();
  const x = r.left + scrollX, y = r.top + scrollY;
  const add = css => { const d = document.createElement('div'); d.className = 'kd-mark';
    d.style.cssText = 'position:absolute;z-index:2147483647;box-sizing:border-box;pointer-events:none;' + css;
    document.body.appendChild(d); return d; };
  add(`left:${x-5}px;top:${y-5}px;width:${r.width+10}px;height:${r.height+10}px;border:3px solid ${color};border-radius:7px`);
  const badge = add(`left:${x+r.width-7}px;top:${y-19}px;width:26px;height:26px;border-radius:13px;background:${color};` +
    'color:#fff;font:bold 15px/26px Arial;text-align:center;box-shadow:0 1px 4px rgba(0,0,0,.4)');
  badge.textContent = n;
}"""


def mark(page, *selectors):
    for i, selector in enumerate(selectors):
        element = page.locator(selector).first
        element.wait_for(timeout=10000)
        page.evaluate(MARK_JS, [element.element_handle(), str(i + 1), COLORS[i % len(COLORS)]])


def shot(page, name, bottom=None, top=0):
    """Знімок від top до низу елемента bottom (або останньої позначки) з відступом."""
    page.evaluate("window.scrollTo(0, 0)")  # інакше фіксована шапка UI потрапляє в середину знімка
    page.wait_for_timeout(200)
    low = page.evaluate("""s => { const els = s ? [document.querySelector(s)] : [...document.querySelectorAll('.kd-mark')];
        return Math.max(...els.filter(Boolean).map(e => e.getBoundingClientRect().bottom + scrollY), 0) }""", bottom)
    full = page.evaluate("document.documentElement.scrollHeight")
    height = min(full, max(low + 50, top + 420)) - top
    page.screenshot(path=str(OUT / f"{name}.png"), full_page=True, clip={"x": 0, "y": top, "width": 1280, "height": height})
    page.evaluate("document.querySelectorAll('.kd-mark').forEach(e => e.remove())")
    print(name)


def go(page, path, wait=1500):
    page.goto(f"{UI}/{path}")
    page.reload()
    page.wait_for_timeout(wait)


def expand(page, title):
    box = page.locator(section(title)).first
    box.wait_for(state="attached")
    if "section-invisible" in box.get_attribute("class"):
        box.locator("> h2").click()
        page.wait_for_timeout(700)


def section(title):
    return f'#main div:has(> h2:has-text("{title}"))'


def dotnet(*args, background=False):
    command = DOTNET + ["run", *args]
    if background:
        return subprocess.Popen(command, cwd=SAMPLES, env=ENV, stdout=subprocess.DEVNULL, start_new_session=True)
    subprocess.run(command, cwd=SAMPLES, env=ENV, check=True)


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    with sync_playwright() as p:
        browser = p.chromium.launch(channel="chrome")
        page = browser.new_page(viewport={"width": 1280, "height": 800}, device_scale_factor=2)
        page.on("dialog", lambda d: d.accept())

        page.goto(UI)
        page.fill("input[name=username]", "guest")
        page.fill("input[name=password]", "guest")
        page.wait_for_timeout(500)
        mark(page, "input[name=username]", "input[name=password]", "input[type=submit]")
        shot(page, "01-login")
        page.click("input[type=submit]")
        page.wait_for_timeout(2500)

        go(page, "#/", 8000)
        expand(page, "Ports and contexts")
        mark(page, "#menu ul#tabs", section("Totals"), section("Nodes"), section("Ports and contexts"))
        shot(page, "02-overview")

        go(page, "#/queues")
        expand(page, "Add a new queue")
        page.select_option("select[name=queuetype]", "quorum")
        page.wait_for_timeout(500)
        page.fill("form[action='#/queues'] input[name=name]", "orders")
        mark(page, "select[name=queuetype]", "form[action='#/queues'] input[name=name]",
             "form[action='#/queues'] input[type=submit]")
        shot(page, "03-add-queue")
        page.click("form[action='#/queues'] input[type=submit]")
        page.wait_for_timeout(1500)

        go(page, "#/exchanges")
        expand(page, "Add a new exchange")
        form = "form[action='#/exchanges']"
        page.fill(f"{form} input[name=name]", "shop.events")
        page.select_option(f"{form} select[name=type]", "topic")
        mark(page, f"{form} input[name=name]", f"{form} select[name=type]", f"{form} input[type=submit]")
        shot(page, "04-add-exchange")
        page.click(f"{form} input[type=submit]")
        page.wait_for_timeout(1500)
        mark(page, "#main a:text-is('shop.events')")
        shot(page, "05-exchange-list", bottom="#main table.list")

        go(page, "#/exchanges/%2F/shop.events")
        expand(page, "Bindings")
        form = "form[action='#/bindings']"
        page.fill(f"{form} input[name=destination]", "orders")
        page.fill(f"{form} input[name=routing_key]", "order.*")
        mark(page, f"{form} input[name=destination]", f"{form} input[name=routing_key]", f"{form} input[type=submit]")
        shot(page, "06-add-binding")
        page.click(f"{form} input[type=submit]")
        page.wait_for_timeout(1500)
        mark(page, f"{section('Bindings')} table.list")
        shot(page, "07-binding-created")

        expand(page, "Publish message")
        form = "form[action='#/exchanges/publish']"
        page.fill(f"{form} input[name=routing_key]", "order.paid")
        page.fill(f"{form} textarea[name=payload]", '{"orderId": 42, "total": 1250}')
        page.click(f"{form} input[type=submit]")
        page.wait_for_timeout(700)
        page.evaluate("window.scrollTo(0, 0)")  # повідомлення UI прив'язане до вікна
        mark(page, f"{form} input[name=routing_key]", f"{form} textarea[name=payload]",
             f"{form} input[type=submit]", ".form-popup-info")
        top = page.evaluate("document.querySelector('form[action=\"#/exchanges/publish\"]').getBoundingClientRect().top + scrollY") - 90
        shot(page, "08-publish", top=0)

        go(page, "#/queues/%2F/orders", 7000)
        expand(page, "Get messages")
        form = "form[action='#/queues/get']"
        page.click(f"{form} input[type=submit]")
        page.wait_for_timeout(1500)
        mark(page, f"{form} select[name=ackmode]", f"{form} input[type=submit]", "#msg-wrapper table.facts", "#msg-wrapper pre.msg-payload")
        top = page.evaluate("document.querySelector('form[action=\"#/queues/get\"]').getBoundingClientRect().top + scrollY") - 130
        shot(page, "09-get-message", top=max(top, 0))

        dotnet("producer.cs")
        time.sleep(8)
        go(page, "#/queues", 7000)
        row = "#main table.list tbody tr:has(a:text-is('emails'))"
        mark(page, "#main a:text-is('emails')", f"{row} td:nth-last-child(6)")
        shot(page, "10-queues-ready", bottom="#main table.list")

        holder = dotnet("hold.cs", background=True)
        try:
            time.sleep(14)
            go(page, "#/queues", 6000)
            mark(page, f"{row} td:nth-last-child(6)", f"{row} td:nth-last-child(5)", f"{row} td:nth-last-child(4)")
            shot(page, "11-queues-unacked", bottom="#main table.list")

            go(page, "#/connections", 6000)
            mark(page, "#main table.list tbody tr:has-text('email-worker')")
            shot(page, "12-connections", bottom="#main table.list")

            go(page, "#/channels", 6000)
            mark(page, "#main table.list tbody tr")
            shot(page, "13-channels", bottom="#main table.list")

            go(page, "#/queues/%2F/emails", 6000)
            expand(page, "Consumers")
            mark(page, f"{section('Consumers')} table.list")
            shot(page, "14-queue-consumers")
        finally:
            os.killpg(holder.pid, signal.SIGKILL)

        time.sleep(7)
        go(page, "#/queues", 6000)
        mark(page, f"{row} td:nth-last-child(6)", f"{row} td:nth-last-child(5)")
        shot(page, "15-queues-after-kill", bottom="#main table.list")

        dotnet("retry-dlq.cs", "--", "--keep")
        go(page, "#/queues/%2F/sms", 6000)
        mark(page, "#main table.facts")
        shot(page, "16-queue-arguments")

        go(page, "#/queues/%2F/sms.dead", 6000)
        expand(page, "Get messages")
        page.click("form[action='#/queues/get'] input[type=submit]")
        page.wait_for_timeout(1500)
        mark(page, "#msg-wrapper table.facts", "#msg-wrapper pre.msg-payload")
        top = page.evaluate("document.querySelector('form[action=\"#/queues/get\"]').getBoundingClientRect().top + scrollY") - 60
        shot(page, "17-dead-letter", top=max(top, 0))

        go(page, "#/vhosts")
        expand(page, "Add a new virtual host")
        form = "form[action='#/vhosts']"
        page.fill(f"{form} input[name=name]", "shop")
        mark(page, f"{form} input[name=name]", f"{form} input[type=submit]")
        shot(page, "18-add-vhost")
        page.click(f"{form} input[type=submit]")
        page.wait_for_timeout(1500)

        go(page, "#/users")
        expand(page, "Add a user")
        form = "form[action='#/users-add']"
        page.fill(f"{form} input[name=username]", "shop-app")
        page.fill(f"{form} input[name=password]", "dev-only-password")
        page.fill(f"{form} input[name=password_confirm]", "dev-only-password")
        mark(page, f"{form} input[name=username]", f"{form} input[name=password]", f"{form} input[type=submit]")
        shot(page, "19-add-user")
        page.click(f"{form} input[type=submit]")
        page.wait_for_timeout(1500)

        go(page, "#/users/shop-app")
        expand(page, "Permissions")
        form = "form[action='#/permissions']"
        page.select_option(f"{form} select[name=vhost]", "shop")
        mark(page, f"{form} select[name=vhost]", f"{form} input[name=configure]", f"{form} input[name=write]",
             f"{form} input[name=read]", f"{form} input[type=submit]")
        shot(page, "20-permissions")
        page.click(f"{form} input[type=submit]")
        page.wait_for_timeout(1500)

        go(page, "#/policies")
        expand(page, "Add / update a policy")
        form = "form[action='#/policies']"
        page.fill(f"{form} input[name=name]", "sms-retry")
        page.fill(f"{form} input[name=pattern]", "^sms$")
        page.select_option(f"{form} select[name=apply-to]", "quorum_queues")
        page.locator(f"{form} input[name=definition_1_mfkey]").press_sequentially("delayed-retry-type")
        page.locator(f"{form} input[name=definition_1_mfvalue]").press_sequentially("all")
        page.wait_for_timeout(300)
        page.locator(f"{form} input[name=definition_2_mfkey]").press_sequentially("delayed-retry-min")
        page.locator(f"{form} input[name=definition_2_mfvalue]").press_sequentially("1000")
        page.select_option(f"{form} select[name=definition_2_mftype]", "number")
        page.wait_for_timeout(300)
        page.locator(f"{form} input[name=definition_3_mfkey]").press_sequentially("delayed-retry-max")
        page.locator(f"{form} input[name=definition_3_mfvalue]").press_sequentially("30000")
        page.select_option(f"{form} select[name=definition_3_mftype]", "number")
        mark(page, f"{form} input[name=name]", f"{form} input[name=pattern]", f"{form} select[name=apply-to]",
             f"{form} input[name=definition_1_mfkey]", f"{form} input[type=submit]")
        shot(page, "21-add-policy")
        page.click(f"{form} input[type=submit]")
        page.wait_for_timeout(1500)
        mark(page, "#main table.list tbody tr:has-text('sms-retry')")
        shot(page, "22-policy-list", bottom="#main table.list")

        go(page, "#/")
        expand(page, "Export definitions")
        mark(page, f"{section('Export definitions')} input[type=submit], {section('Export definitions')} button")
        top = page.evaluate("[...document.querySelectorAll('#main h2')].find(h => h.textContent.trim() === 'Export definitions').getBoundingClientRect().top + scrollY") - 200
        shot(page, "23-export", top=max(top, 0))
        browser.close()


if __name__ == "__main__":
    main()
