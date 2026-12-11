"""Static storyboard boards for background-06-concept (what background services are for).

Run from tools/hyperframes: python3 aspnet-notifications/gen_bg06_concept.py
"""
import re
from pathlib import Path

from gen_bg06_boards import (BLUE, GOLD, GREEN, HEAD, INK, LAV, MU, RED, MONO, box, caption, check, database,
                             envelope, header, rack, svg, text, window, write)

ICONS = Path("/Users/arakviel/Work/media-assets/icons/duotone")


def icon(name, x, y, size, color):
    body = (ICONS / f"{name}-duotone.svg").read_text()
    inner = re.search(r"<svg[^>]*>(.*)</svg>", body, re.S).group(1)
    return (f'<svg style="position:absolute;left:{x}px;top:{y}px" width="{size}" height="{size}" '
            f'viewBox="0 0 256 256" fill="{color}">{inner}</svg>')


def panel(x, y, w, h, border="rgba(255,255,255,.1)", inner=""):
    return box(x, y, w, h, f"background:#0F1120;border:2px solid {border};border-radius:24px;"
                           "box-shadow:0 30px 60px rgba(0,0,0,.45)", inner)


def person(x, y, color=LAV, hat=False):
    body = (f'<circle cx="75" cy="62" r="40" fill="{color}"/>'
            f'<path d="M8 210C8 140 40 118 75 118S142 140 142 210Z" fill="{color}"/>')
    if hat:
        body += ('<path d="M40 30C18 22 24 -14 52 -4C60 -30 94 -30 100 -4C128 -14 134 22 110 30L106 46H44Z" '
                 'fill="#FBFAF6"/>')
    return svg(x, y, 150, 210, body)


def ticket(x, y):
    return box(x, y, 250, 150, "background:#FBFAF6;border-radius:10px;transform:rotate(-5deg);"
                               "box-shadow:0 14px 28px rgba(0,0,0,.45)",
               text(30, 18, "талон", 32, "#55566A") + text(30, 62, "№ 202", 56, "#1D1D26", extra="font-weight:700;"))


def note(x, y, s, w=620, opacity=1.0):
    """A notification card as a user sees it."""
    return box(x, y, w, 86, f"background:#FBFAF6;border-radius:14px;box-shadow:0 10px 22px rgba(0,0,0,.4);opacity:{opacity}",
               box(20, 21, 44, 44, f"background:{BLUE};border-radius:22px") + text(84, 20, s, 32, "#1D1D26"))


def boards():
    b = []

    f = header("Кнопка, яка зависає", "проблема", "розсилка всередині HTTP-запиту")
    f += window(260, 262, 1400, 600, "сайт: розсилка")
    f += text(320, 380, "Новини тижня", 54, INK, HEAD)
    f += box(320, 490, 700, 20, "background:#2A2F55;border-radius:10px") + box(320, 540, 560, 20, "background:#2A2F55;border-radius:10px")
    f += box(320, 660, 520, 104, f"background:{BLUE};border-radius:16px", text(60, 26, "Надіслати розсилку", 36, "#0A0B17", extra="font-weight:700;"))
    f += icon("cursor", 760, 720, 96, INK)
    f += svg(1240, 470, 220, 220, f'<circle cx="110" cy="110" r="96" stroke="#2A2F55" stroke-width="22" fill="none"/>'
             f'<path d="M110 14A96 96 0 0 1 206 110" stroke="{GOLD}" stroke-width="22" fill="none" stroke-linecap="round"/>')
    f += text(1255, 730, "очікування…", 36, MU)
    f += caption(f"Користувач чекає, а запит <b style='color:{RED}'>зависає</b>")
    b.append(("c1-hook", f))

    f = header("10 000 листів", "2000 с", "по 200 мс на кожен")
    for i in range(28):
        f += envelope(130 + (i % 7) * 66 + (i % 3) * 8, 760 - (i // 7) * 66 - (i % 2) * 10, 150, rot=(i % 5 - 2) * 4)
    f += text(150, 300, "10 000", 150, GOLD, extra="font-weight:700;")
    f += window(960, 300, 860, 540, "браузер")
    f += icon("warning-circle", 1300, 430, 180, RED)
    f += text(1130, 650, "504 Gateway Timeout", 46, INK, extra="font-weight:700;")
    f += text(1210, 730, "з'єднання розірвано", 36, MU)
    f += caption(f"Понад <b style='color:{GOLD}'>пів години</b> на один запит")
    b.append(("c2-tension", f))

    f = header("Прийняти й відповісти", "202", "роботу виконує хтось інший")
    f += person(150, 430) + person(560, 430, BLUE)
    f += box(110, 620, 700, 220, "background:#6B4A32;border-radius:14px;box-shadow:0 20px 40px rgba(0,0,0,.45)",
             box(0, 0, 700, 26, "background:#8A6242;border-radius:14px 14px 0 0") + text(240, 90, "запит", 54, INK, HEAD))
    f += ticket(300, 480)
    f += box(900, 290, 8, 550, "background:#3A3F5E;border-radius:4px")
    f += person(1100, 420, GREEN, hat=True) + person(1480, 420, GREEN, hat=True)
    f += box(1000, 620, 824, 220, "background:#2B2F45;border-radius:14px", text(210, 100, "фоновий сервіс", 54, INK, HEAD))
    f += icon("cooking-pot", 1300, 470, 170, GOLD)
    f += caption(f"Запит приймає, <b style='color:{GREEN}'>сервіс</b> виконує")
    b.append(("c3-counter", f))

    f = header("Тип 1: за розкладом", "час", "щогодини")
    ticks = "".join(f'<rect x="196" y="22" width="8" height="26" fill="#1D1D26" transform="rotate({i*30} 200 200)"/>' for i in range(12))
    f += svg(180, 360, 400, 400, f'<circle cx="200" cy="200" r="195" fill="#FBFAF6" stroke="{GOLD}" stroke-width="10"/>{ticks}'
             '<path d="M200 200V90M200 200H280" stroke="#1D1D26" stroke-width="14" stroke-linecap="round"/>')
    for i, s in enumerate(["прочитано, 31 день тому", "прочитано, 45 днів тому", "прочитано, 60 днів тому"]):
        f += note(780 + i * 36, 330 + i * 120, s, opacity=1 - i * .1)
    f += icon("trash", 1500, 520, 300, RED)
    f += caption(f"Старі прочитані нотифікації <b style='color:{GOLD}'>видаляються</b>")
    b.append(("c4-schedule", f))

    f = header("Тип 2: опитування", "API", "кожні кілька секунд")
    f += rack(160, 440, 620) + text(160, 700, "фоновий сервіс", 36, MU)
    f += icon("cloud", 1240, 270, 520, BLUE)
    f += text(1380, 735, "зовнішній API", 36, MU)
    f += svg(820, 440, 400, 200, f'<path d="M390 40H20M40 20L14 40L40 60" stroke="{GREEN}" stroke-width="6" fill="none"/>'
             f'<path d="M10 150H380M360 130L386 150L360 170" stroke="#6C7399" stroke-width="6" fill="none" stroke-dasharray="16 12"/>')
    f += box(900, 370, 240, 70, f"background:#171A30;border:3px solid {GREEN};border-radius:12px", text(42, 10, "{ дані }", 36))
    f += text(940, 620, "GET", 36, MU)
    f += caption(f"Сервіс сам <b style='color:{BLUE}'>забирає дані</b>")
    b.append(("c5-polling", f))

    f = header("Тип 3: черга", "листи", "користувач не чекає")
    for i in range(7):
        f += envelope(230 + i * 6, 560 - i * 34, 320)
    f += box(150, 728, 520, 70, "background:#3A3F5E;border-radius:0 0 24px 24px") + text(350, 820, "черга", 36, MU)
    f += envelope(800, 500, 240, rot=-6)
    f += svg(1090, 560, 160, 40, f'<path d="M0 20H150M126 4L152 20L126 36" stroke="{GREEN}" stroke-width="7" fill="none"/>')
    f += rack(1300, 480, 520, units=2) + text(1300, 690, "бере по одній", 36, GOLD)
    f += caption(f"Листи надсилаються <b style='color:{GREEN}'>у фоні</b>")
    b.append(("c6-queue", f))

    f = header("Тип 4: старт і зупинка", "один раз", "StartAsync і StopAsync")
    f += panel(180, 320, 560, 500)
    f += icon("power", 330, 380, 260, GREEN)
    f += box(290, 690, 340, 80, f"background:{GREEN};border-radius:40px", box(266, 6, 68, 68, f"background:{INK};border-radius:34px"))
    for i, (s, col) in enumerate([("старт: порахувати непрочитані", GREEN), ("зупинка: записати в лог", GOLD)]):
        y = 360 + i * 230
        f += panel(860, y, 960, 170, col) + check(910, y + 50, 36) + text(1020, y + 58, s, 40)
    f += caption(f"Разові дії на <b style='color:{GREEN}'>старті</b> й під час <b style='color:{GOLD}'>зупинки</b>")
    b.append(("c7-lifecycle", f))

    f = header("Де межа", "увага", "черга в пам'яті, кілька екземплярів")
    f += text(150, 290, "перезапуск", 40, RED, HEAD)
    f += window(96, 360, 760, 480, "процес застосунку")
    for i in range(8):
        f += envelope(150 + (i % 4) * 170, 480 + (i // 4) * 150, 140, "#5A2233", RED, .6, (i % 3 - 1) * 8)
    f += text(1000, 290, "два екземпляри", 40, GOLD, HEAD)
    f += rack(980, 380, 360, units=2) + rack(980, 620, 360, units=2)
    f += envelope(1440, 420, 170) + envelope(1440, 660, 170)
    f += person(1670, 500)
    f += caption(f"Задача зникне або виконається <b style='color:{RED}'>двічі</b>")
    b.append(("c8-limits", f))

    f = header("Що куди віддавати", "правило", "чи можна втратити задачу")
    f += panel(96, 290, 840, 560, GREEN) + text(150, 330, "можна втратити", 54, GREEN, HEAD)
    f += database(180, 480, 190, 230) + icon("broom", 440, 480, 200, GREEN)
    f += text(150, 770, "BackgroundService: кеш, очищення", 34)
    f += panel(984, 290, 840, 560, RED) + text(1038, 330, "не можна", 54, RED, HEAD)
    f += envelope(1080, 520, 260) + icon("credit-card", 1440, 480, 220, GOLD)
    f += text(1038, 770, "Hangfire або broker: лист про оплату", 34)
    f += caption(f"Важливе виносьте <b style='color:{GOLD}'>за межі процесу</b>")
    b.append(("c9-claim", f))
    return b


if __name__ == "__main__":
    write("background-06-concept", boards())
    rows = [("hook", "c1-hook", "Користувач натискає кнопку розсилки, і запит зависає."),
            ("напруга", "c2-tension", "Десять тисяч листів по двісті мілісекунд: це понад пів години. З'єднання розірветься раніше."),
            ("рішення", "c3-counter", "Запит має лише прийняти задачу й відповісти. Роботу виконує сервіс, який живе разом із застосунком."),
            ("тип 1", "c4-schedule", "Перший тип задач запускає час: щогодини видаляти старі прочитані нотифікації."),
            ("тип 2", "c5-polling", "Другий: кожні кілька секунд забирати дані із зовнішнього API."),
            ("тип 3", "c6-queue", "Третій: задачі із черги, на які користувач не повинен чекати, наприклад листи."),
            ("тип 4", "c7-lifecycle", "І разові дії під час старту та зупинки застосунку."),
            ("межа", "c8-limits", "Є межа. Перезапуск стирає чергу в пам'яті, а два екземпляри застосунку виконають задачу двічі."),
            ("теза", "c9-claim", "Кеш і очищення підходять. Лист про оплату віддавайте Hangfire або broker.")]
    md = ("# background-06-concept — сториборд\n\nГолос: Gemini TTS (Puck). Без музики. 1920×1080 @ 60 fps. "
          "Довгі паузи між блоками.\n\n| # | Ритм | Кадр | Озвучення |\n|---|---|---|---|\n")
    md += "".join(f"| {i} | {a} | {c} | {d} |\n" for i, (a, c, d) in enumerate(rows, 1))
    md += ("\nДані зі статті: 10 000 листів × 200 мс, 202, чотири види задач, межі черги. "
           "Касир і кухня — власна аналогія. «504 Gateway Timeout» — ілюстрація обриву з'єднання.\n")
    (Path(__file__).parent / "background-06-concept/STORYBOARD.md").write_text(md, encoding="utf-8")
