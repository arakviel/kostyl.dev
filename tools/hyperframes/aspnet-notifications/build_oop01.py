"""oop-01-reference: intro video for the classes-and-objects lecture.
Run from tools/hyperframes/aspnet-notifications: python3 build_oop01.py
"""
import math
import shutil
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
import build_bg06
from build_bg06 import build
from gen_bg06_boards import BLUE, GOLD, GREEN, HEAD, INK, LAV, LOGO, MONO, MU, RED, box, check, header, svg, text, window
from gen_bg06_concept import icon, panel

OUT = Path(__file__).resolve().parent.parent / "csharp-oop"
PROJECT = "oop-01-reference"


def G(*parts, overlap=False):
    return '<div ' + ('data-layout-allow-overlap="true" ' if overlap else '') + 'style="position:absolute;left:0px;top:0px;width:1920px;height:1080px">' + "".join(parts) + "</div>"


def frame(title, tag, sub, *groups):
    return header(title, tag, sub) + "".join(groups)


def ptr(x1, y1, x2, y2, color=BLUE):
    a = math.atan2(y2 - y1, x2 - x1)
    hx, hy = x2 - 22 * math.cos(a), y2 - 22 * math.sin(a)
    px, py = 12 * math.sin(a), -12 * math.cos(a)
    return svg(0, 0, 1920, 1080,
               f'<path d="M{x1} {y1}L{hx:.0f} {hy:.0f}" stroke="{color}" stroke-width="7" fill="none"/>'
               f'<polygon points="{x2},{y2} {hx + px:.0f},{hy + py:.0f} {hx - px:.0f},{hy - py:.0f}" fill="{color}"/>')


def slot(x, y, name, value, color=BLUE, w=420):
    return box(x, y, w, 120, f"background:#0F1120;border:3px solid {color};border-radius:18px",
               text(28, 30, name, 48, INK, MONO) + text(150, 30, value, 48, color, MONO))


def obj(x, y, title, lines, color=GREEN, w=670, h=210, dim=False):
    body = "".join(text(36, 70 + i * 62, s, 44, INK, MONO) for i, s in enumerate(lines))
    return box(x, y, w, h, f"background:#10281F;border:3px solid {color};border-radius:18px;"
                           f"box-shadow:0 20px 40px rgba(0,0,0,.4)" + (";opacity:.45;border-style:dashed" if dim else ""),
               text(28, 8, title, 32, color, MONO) + body)


def code(x, y, s, w=760):
    return box(x, y, w, 100, "background:#1E1E1E;border:1px solid rgba(255,255,255,.12);border-radius:14px",
               text(32, 20, s, 48, "#DCDCAA", MONO))


def zone(x, y, w, h, title, color):
    return panel(x, y, w, h, color) + text(x + 40, y + 24, title, 40, color, HEAD)


def frames():
    f = {}
    f["d1"] = frame("Змінна — не об'єкт", "Book b;", "один рядок, дві мови",
                    G(panel(130, 300, 790, 520, BLUE), text(180, 330, "C++", 54, BLUE, HEAD)),
                    G(code(180, 400, "Book b;", 360), ptr(360, 510, 360, 580),
                      obj(180, 590, "об'єкт Book", ["pages = 0", "year  = 0"], h=200, w=690)),
                    G(panel(1000, 300, 790, 520, GOLD), text(1050, 330, "C#", 54, GOLD, HEAD)),
                    G(code(1050, 400, "Book b;", 360), slot(1050, 640, "b", "null", GOLD, 400)),
                    G(check(850, 340, 40, ok=True), check(1720, 340, 40, ok=False)))
    f["d2"] = frame("Змінна класу — посилання", "reference", "адреса об'єкта в купі",
                    G(zone(130, 300, 700, 530, "стек: змінні", BLUE)),
                    G(zone(1000, 300, 790, 530, "керована купа", GREEN),
                      text(1130, 560, "порожньо", 48, MU, HEAD)),
                    G(slot(190, 440, "b", "адреса", BLUE, 560)),
                    G(slot(190, 440, "b", "null", GOLD, 560), box(790, 470, 60, 8, f"background:{GOLD};border-radius:4px"),
                      text(190, 600, "нікуди не вказує", 40, GOLD), overlap=True))
    f["d3"] = frame("new створює об'єкт", "new Book()", "пам'ять у купі і посилання",
                    G(code(130, 270, "b = new Book();", 700)),
                    G(zone(130, 400, 700, 430, "стек: змінні", BLUE)),
                    G(zone(1000, 400, 790, 430, "керована купа", GREEN)),
                    G(slot(190, 540, "b", "→", BLUE, 560)),
                    G(obj(1060, 530, "об'єкт Book", ["pages = 0", "year  = 0"], h=230)),
                    G(ptr(750, 600, 1050, 640)))
    f["d4"] = frame("Присвоєння копіює посилання", "b = a", "об'єкт один",
                    G(code(130, 270, "Point b = a;", 700)),
                    G(zone(130, 400, 700, 430, "стек: змінні", BLUE)),
                    G(zone(1000, 400, 790, 430, "керована купа", GREEN)),
                    G(slot(190, 500, "a", "→", BLUE, 560)),
                    G(obj(1060, 510, "об'єкт Point", ["x = 1", "y = 2"], h=230)),
                    G(ptr(750, 560, 1050, 610)),
                    G(slot(190, 660, "b", "→", LAV, 560)),
                    G(ptr(750, 720, 1050, 660, LAV)))
    f["d5"] = frame("Зміна видна через обидва імені", "b.x = 100", "a.x теж 100",
                    G(code(130, 270, "b.x = 100;", 700)),
                    G(zone(130, 400, 700, 430, "стек: змінні", BLUE)),
                    G(zone(1000, 400, 790, 430, "керована купа", GREEN)),
                    G(slot(190, 500, "a", "→", BLUE, 560)),
                    G(obj(1060, 510, "об'єкт Point", ["x = 100", "y = 2"], GOLD, h=230)),
                    G(ptr(750, 560, 1050, 610)),
                    G(slot(190, 660, "b", "→", LAV, 560)),
                    G(ptr(750, 720, 1050, 660, LAV)),
                    G(text(1100, 760, "a.x = 100", 44, BLUE, MONO), text(1400, 760, "b.x = 100", 44, LAV, MONO)))
    f["d6"] = frame("Однакові дані — різні об'єкти", "a == c", "порівнюються посилання",
                    G(box(130, 270, 700, 100, f"background:#0F1120;border:3px solid {RED};border-radius:14px",
                          text(32, 20, "a == c", 48, INK, MONO) + text(400, 20, "False", 48, RED, MONO))),
                    G(zone(130, 400, 700, 450, "стек: змінні", BLUE)),
                    G(zone(1000, 400, 790, 450, "керована купа", GREEN)),
                    G(slot(190, 500, "a", "→", BLUE, 560)),
                    G(obj(1060, 480, "об'єкт Point", ["x = 100, y = 2"], h=140, w=670)),
                    G(ptr(750, 560, 1050, 550)),
                    G(slot(190, 680, "c", "→", LAV, 560)),
                    G(obj(1060, 670, "інший об'єкт Point", ["x = 100, y = 2"], LAV, h=140, w=670)),
                    G(ptr(750, 740, 1050, 740, LAV)))
    f["d7"] = frame("Без посилань — недосяжний", "GC", "збирач сміття прибирає",
                    G(zone(130, 300, 700, 530, "стек: змінні", BLUE)),
                    G(slot(190, 440, "a", "null", GOLD, 560), slot(190, 620, "b", "null", GOLD, 560)),
                    G(zone(1000, 300, 790, 530, "керована купа", GREEN)),
                    G(obj(1060, 400, "об'єкт Point", ["x = 100", "y = 2"], RED, h=230, dim=True)),
                    G(icon("broom", 1270, 660, 130, GOLD), text(1430, 690, "збирач сміття", 44, GOLD, HEAD)))
    f["d8"] = frame("Підсумок", "три правила", "посилання замість об'єкта",
                    G(panel(130, 320, 520, 500, GOLD), icon("prohibit", 260, 400, 250, GOLD),
                      text(190, 700, "без new — null", 44, INK, HEAD)),
                    G(panel(700, 320, 520, 500, BLUE), icon("link", 830, 400, 250, BLUE),
                      text(750, 700, "b = a — один\nоб'єкт", 44, INK, HEAD)),
                    G(panel(1270, 320, 520, 500, GREEN), icon("copy", 1400, 400, 250, GREEN),
                      text(1320, 700, "копію створюють\nвручну", 44, INK, HEAD)))
    return f


def up(i, line, frac): return ([i], "up", line, frac)
def pop(i, line, frac): return ([i], "pop", line, frac)


SPEC = dict(
    lead=0.5, gap=0.9, tail=1.7, end=3.0, frames=frames(),
    scenes=[
        ("d1", [1], [pop(2, 0, 0), up(3, 0, .15), pop(4, 0, .5), up(5, 0, .6), pop(6, 0, .8)]),
        ("d2", [2, 3], [pop(2, 0, 0), pop(3, 0, .1), up(4, 0, .35), ([4], "gone", 1, .3), up(5, 1, .35)]),
        ("d3", [4], [up(2, 0, 0), pop(3, 0, .1), pop(4, 0, .1), up(5, 0, .3), pop(6, 0, .45), ([7], "wipe", 0, .7)]),
        ("d4", [5, 6], [up(2, 0, 0), pop(3, 0, .1), pop(4, 0, .1), up(5, 0, .1), pop(6, 0, .1), ([7], "wipe", 0, .4),
                        up(8, 1, .1), ([9], "wipe", 1, .4)]),
        ("d5", [7], [up(2, 0, 0), pop(3, 0, .05), pop(4, 0, .05), up(5, 0, .05), pop(6, 0, .05), ([7], "wipe", 0, .05),
                     up(8, 0, .05), ([9], "wipe", 0, .05), ([6], "pulse", 0, .45), up(10, 0, .55)]),
        ("d6", [8], [up(2, 0, 0), pop(3, 0, .05), pop(4, 0, .05), up(5, 0, .05), pop(6, 0, .05), ([7], "wipe", 0, .1),
                     up(8, 0, .15), pop(9, 0, .15), ([10], "wipe", 0, .2), ([2], "shake", 0, .75)]),
        ("d7", [9], [pop(2, 0, 0), up(3, 0, .05), pop(4, 0, .05), pop(5, 0, .3), up(6, 0, .6)]),
        ("d8", [10], [pop(2, 0, .1), pop(3, 0, .4), pop(4, 0, .7)]),
    ],
    extra={},
    subs={
        1: ["Оголошення <b>Book b</b> у C++", "створює об'єкт. А в C# — <b class='r'>ні</b>"],
        2: ["Змінна класу — це <b>посилання</b>:", "адреса об'єкта в керованій купі"],
        3: ["Поки об'єкта немає,", "посилання дорівнює <b>null</b>"],
        4: ["Оператор <b>new</b> створює об'єкт у купі", "й повертає посилання на нього"],
        5: ["Присвоєння копіює <b>посилання</b>,", "а не об'єкт"],
        6: ["Після <b>b = a</b> обидві змінні", "вказують на <b class='n'>один</b> об'єкт"],
        7: ["Змінили <b>b.x</b> на 100 —", "і <b>a.x</b> теж стало 100"],
        8: ["Однакові дані — <b class='r'>різні</b> об'єкти:", "<b>a == c</b> дає False"],
        9: ["Якщо посилань не лишилось,", "об'єкт прибирає <b>збирач сміття</b>"],
        10: ["Без <b>new</b> — null, <b>b = a</b> дає спільний об'єкт,", "копію створюють вручну"],
    },
    sfx=[("d1", 0, .5, "ui-pop-in"), ("d1", 0, .8, "notify-error-soft"), ("d2", 0, .3, "ui-pop-in"),
         ("d2", 1, .35, "notify-error-soft"), ("d3", 0, .45, "ui-pop-in"), ("d4", 0, .1, "ui-pop-in"),
         ("d4", 1, .1, "ui-click-soft"), ("d5", 0, .45, "ui-select-warm"), ("d6", 0, .75, "notify-error-soft"),
         ("d7", 0, .6, "whoosh-fast-light"), ("d8", 0, .1, "ui-click-soft"), ("d8", 0, .4, "ui-click-soft"),
         ("d8", 0, .7, "ui-click-soft")],
)

if __name__ == "__main__":
    p = OUT / PROJECT
    for d in ("assets/sfx", "compositions"):
        (p / d).mkdir(parents=True, exist_ok=True)
    shutil.copy(LOGO, p / "assets/logo.svg")
    ref = build_bg06.ROOT / "amqp-14-topic-routing"
    for name in ("hyperframes.json", "package.json"):
        (p / name).write_text((ref / name).read_text().replace("amqp-14-topic-routing", PROJECT))
    (p / "meta.json").write_text(f'{{"id": "{PROJECT}", "name": "{PROJECT}"}}\n')
    build_bg06.ROOT = OUT
    build(PROJECT, SPEC)
