"""webpush-07-intro and webpush-07-closed-page: frames and animation.

Each frame is header + groups; group N is element N+2 for build_bg06.build.
Run from tools/hyperframes: python3 aspnet-notifications/build_wp07.py
"""
import shutil

from build_bg06 import ROOT, build
from gen_bg06_boards import (BLUE, GOLD, GREEN, HEAD, INK, LAV, LOGO, MU, RED, box, check, envelope, header,
                             rack, svg, text, window)
from gen_bg06_concept import icon, panel, person

DARK = "#1D1D26"


def G(*parts):
    return ('<div style="position:absolute;left:0px;top:0px;width:1920px;height:1080px">' + "".join(parts) + "</div>")


def frame(title, tag, sub, *groups):
    return header(title, tag, sub) + "".join(groups)


def label(x, y, s, color=MU, size=36, font=None):
    return text(x, y, s, size, color) if not font else text(x, y, s, size, color, font)


def browser(x, y, w, h, tab="Магазин", tab_color=INK, inner=""):
    """Browser window with a tab strip and an address bar."""
    dots = "".join(box(22 + i * 30, 22, 16, 16, f"border-radius:8px;background:{c}")
                   for i, c in enumerate(["#FF5F57", "#FEBC2E", "#28C840"]))
    bar = box(0, 0, w, 60, "background:#1B1E33", dots)
    url = box(0, 60, w, 62, "background:#242842",
              box(20, 9, w - 40, 44, "background:#0F1120;border-radius:22px", text(24, 5, "localhost:5120", 28, MU)))
    tabs = box(x + 130, y + 12, 280, 48, "background:#242842;border-radius:12px 12px 0 0",
               text(22, 4, tab, 30, tab_color) + text(236, 2, "×", 34, MU))
    return box(x, y, w, h, "background:#0F1120;border:1px solid rgba(255,255,255,.1);border-radius:20px;"
                           "box-shadow:0 30px 60px rgba(0,0,0,.45);overflow:hidden", bar + url + inner), tabs


def toast(x, y, title, body, w=700):
    """System notification card."""
    return box(x, y, w, 170, "background:#FBFAF6;border-radius:22px;box-shadow:0 24px 50px rgba(0,0,0,.55)",
               box(28, 40, 90, 90, f"background:{GOLD};border-radius:20px", icon("bell", 14, 14, 62, "#0A0B17"))
               + text(144, 34, title, 40, DARK, extra="font-weight:700;") + text(144, 96, body, 32, "#55566A"))


def cloud(x, y, size, text_="push service", color=BLUE):
    return icon("cloud", x, y, size, color) + text(int(x + size * .27), int(y + size * .86), text_, 36, MU)


def arrow(x1, y, x2, color=GREEN, dashed=False):
    w = abs(x2 - x1)
    d = f"M0 20H{w - 8}M{w - 28} 4L{w - 4} 20L{w - 28} 36" if x2 > x1 else f"M{w} 20H8M28 4L4 20L28 36"
    dash = ' stroke-dasharray="18 12"' if dashed else ""
    return svg(min(x1, x2), y - 20, w, 40, f'<path d="{d}" stroke="{color}" stroke-width="7" fill="none"{dash}/>')


def subscription_card(x, y):
    return box(x, y, 800, 330, "background:#FBFAF6;border-radius:18px;box-shadow:0 24px 50px rgba(0,0,0,.5)",
               box(0, 0, 800, 18, f"background:{BLUE};border-radius:18px 18px 0 0")
               + text(40, 44, "push subscription", 44, DARK, extra="font-weight:700;")
               + text(40, 130, "endpoint  https://fcm.googleapis.com/…", 32, "#55566A")
               + text(40, 190, "p256dh    публічний ключ браузера", 32, "#55566A")
               + text(40, 250, "auth      секрет, 16 байтів", 32, "#55566A"))


# ---------- intro ----------

def intro_frames():
    f = {}
    win, tab = browser(240, 280, 1000, 560, inner=text(60, 190, "Кошик: 1 товар", 54, INK, HEAD)
                       + box(60, 300, 560, 20, "background:#2A2F55;border-radius:10px")
                       + box(60, 350, 420, 20, "background:#2A2F55;border-radius:10px"))
    f["a1"] = frame("Вкладку вже закрито", "замовлення", "а новина з'явилась щойно",
                    G(win), G(tab, icon("cursor", 610, 320, 90, INK)),
                    G(box(1370, 420, 360, 300, "background:#C79A63;border-radius:16px;box-shadow:0 24px 40px rgba(0,0,0,.45)",
                          box(150, 0, 60, 300, "background:#A87F4D")), label(1420, 750, "відправлено", GREEN, 40)),
                    G(icon("question", 1480, 220, 150, GOLD)))
    cards = [G(panel(130 + i * 570, 330, 520, 460), icon("globe", 280 + i * 570, 380, 220, BLUE),
               text(190 + i * 570, 640, name, 54, INK, HEAD)) for i, name in enumerate(["SSE", "WebSockets", "SignalR"])]
    crosses = [G(check(510 + i * 570, 300, 46, ok=False)) for i in range(3)]
    f["a2"] = frame("Лише відкрита сторінка", "з'єднання", "закрили вкладку — зв'язку немає", *cards, *crosses)
    f["a3"] = frame("Посередник", "Web Push", "стандарт RFC 8030",
                    G(rack(140, 470, 440), label(210, 730, "ваш сервер")),
                    G(cloud(710, 270, 500)),
                    G(person(1530, 470), box(1420, 640, 380, 230, "background:#2B2F45;border-radius:18px",
                                             text(105, 80, "браузер", 44, INK, HEAD))),
                    G(arrow(600, 520, 760)), G(arrow(1190, 520, 1450), envelope(1250, 400, 140)),
                    G(arrow(1450, 590, 1190, BLUE, True), label(1210, 620, "постійний зв'язок", BLUE, 30)))
    f["a4"] = frame("Чотири учасники", "4", "хто за що відповідає",
                    G(panel(150, 280, 780, 270, GREEN), rack(190, 320, 330, units=2), text(560, 380, "ваш\nсервер", 44, INK, HEAD)),
                    G(panel(990, 280, 780, 270, BLUE), icon("cloud", 1040, 300, 230, BLUE), text(1330, 380, "push\nservice", 44, INK, HEAD)),
                    G(panel(150, 590, 780, 270, GOLD), icon("gear", 220, 630, 190, GOLD), text(480, 690, "service worker", 44, INK, HEAD)),
                    G(panel(990, 590, 780, 270, LAV), icon("identification-card", 1060, 630, 190, LAV), text(1340, 690, "підписка", 44, INK, HEAD)))
    win, tab = browser(150, 300, 720, 500, inner=box(80, 230, 560, 100, f"background:{BLUE};border-radius:16px",
                                                      text(60, 24, "Увімкнути сповіщення", 36, "#0A0B17")))
    f["a5"] = frame("Підписку видає браузер", "endpoint", "після згоди користувача",
                    G(win, tab), G(arrow(890, 560, 1000)), G(subscription_card(1020, 390)),
                    G(icon("cursor", 660, 600, 90, INK)))
    f["a6"] = frame("Два набори ключів", "ключі", "хто надсилає і хто прочитає",
                    G(panel(130, 300, 790, 520, GOLD), text(180, 340, "VAPID", 54, GOLD, HEAD),
                      icon("certificate", 380, 440, 260, GOLD), text(220, 740, "підпис вашого сервера", 36, INK)),
                    G(panel(1000, 300, 790, 520, GREEN), text(1050, 340, "p256dh + auth", 54, GREEN, HEAD),
                      envelope(1190, 480, 360), icon("lock", 1300, 500, 150, "#1E9E66"),
                      text(1090, 740, "зашифровано для браузера", 36, INK)),
                    G(icon("cloud", 885, 750, 150, BLUE), icon("eye-slash", 932, 795, 56, RED)))
    f["a7"] = frame("Коли сайт не відкритий", "навіщо", "приклади подій",
                    G(box(780, 260, 360, 620, "background:#2B2F45;border-radius:56px;box-shadow:0 30px 60px rgba(0,0,0,.5)",
                          box(18, 18, 324, 584, "background:#0F1120;border-radius:42px")
                          + box(120, 30, 120, 26, "background:#2B2F45;border-radius:13px"))),
                    G(toast(150, 380, "Замовлення", "вже відправлено", 600), arrow(770, 465, 860)),
                    G(toast(1170, 580, "Чат", "вам відповіли", 600), arrow(1160, 665, 1070)))
    f["a8"] = frame("Без гарантій", "обмеження", "важливе дублюють",
                    G(panel(130, 300, 720, 480, GOLD), toast(170, 360, "Дозволити?", "сповіщення від сайту", 640),
                      box(180, 590, 290, 100, "background:#2A2F55;border-radius:16px", text(52, 24, "Блокувати", 36)),
                      box(500, 590, 290, 100, f"background:{BLUE};border-radius:16px", text(55, 24, "Дозволити", 36, "#0A0B17"))),
                    G(text(990, 330, "201", 150, GOLD, extra="font-weight:700;"), text(1330, 380, "≠ побачив", 54, RED, HEAD)),
                    G(envelope(990, 580, 280), label(1070, 790, "лист", INK)),
                    G(box(1420, 560, 340, 230, "background:#FBFAF6;border-radius:16px",
                          box(0, 0, 340, 50, f"background:{BLUE};border-radius:16px 16px 0 0")
                          + icon("bell", 115, 85, 110, DARK)), label(1480, 810, "у застосунку", INK)))
    return f


# ---------- closed page ----------

def closed_frames():
    f = {}
    win, tab = browser(240, 280, 1000, 560, inner=text(60, 190, "Замовлення № 42", 54, INK, HEAD)
                       + box(60, 300, 560, 20, "background:#2A2F55;border-radius:10px"))
    f["b1"] = frame("Вкладку закрито", "задача", "як повідомити про замовлення?",
                    G(win), G(tab, icon("cursor", 610, 320, 90, INK)),
                    G(rack(1370, 520, 420), label(1470, 780, "ваш сервер")), G(icon("question", 1500, 270, 170, GOLD)))
    f["b2"] = frame("Адреса в push service", "endpoint", "браузер отримав її під час підписки",
                    G(cloud(150, 290, 520)), G(arrow(670, 560, 880)), G(subscription_card(910, 390)))
    f["b3"] = frame("Звичайний POST", "201 Created", "тіло зашифроване, запит підписаний VAPID",
                    G(rack(130, 450, 430), label(230, 710, "ваш сервер")), G(cloud(1290, 270, 520)),
                    G(arrow(600, 560, 1280)),
                    G(envelope(700, 420, 220), icon("lock", 760, 380, 100, GOLD), label(660, 610, "POST endpoint", INK, 40)),
                    G(box(650, 740, 520, 110, f"background:#0F1120;border:3px solid {GREEN};border-radius:16px",
                          text(40, 26, "201 Created", 44, GREEN))))
    f["b4"] = frame("Service worker прокинувся", "push", "відкрита сторінка не потрібна",
                    G(cloud(110, 270, 430)), G(arrow(560, 520, 780), envelope(580, 390, 150)),
                    G(window(800, 300, 500, 440, "sw.js", "#1E1E1E", "#252526"), icon("gear", 950, 400, 200, GOLD),
                      text(850, 650, "showNotification()", 36, "#DCDCAA")),
                    G(toast(1120, 730, "Замовлення", "Ваше замовлення відправлено", 690)))
    f["b5"] = frame("Браузер вимкнений", "TTL", "push service тримає повідомлення",
                    G(box(150, 330, 620, 400, "background:#2B2F45;border-radius:26px 26px 8px 8px",
                          box(20, 20, 580, 360, "background:#05060C;border-radius:10px") + icon("power", 255, 130, 130, "#565C85")),
                      box(100, 730, 720, 40, "background:#454A66;border-radius:0 0 30px 30px")),
                    G(cloud(1150, 250, 560)), G(envelope(1330, 440, 200)),
                    G(icon("hourglass", 1000, 600, 170, GOLD), label(960, 800, "TTL: 24 год", GOLD, 40)),
                    G(toast(180, 440, "Замовлення", "Кур'єр уже в дорозі", 560)))
    f["b6"] = frame("Три речі", "підсумок", "щоб дістатися до закритої сторінки",
                    G(panel(130, 320, 520, 500, LAV), icon("identification-card", 260, 400, 260, LAV), text(280, 720, "підписка", 44, INK, HEAD)),
                    G(panel(700, 320, 520, 500, GOLD), icon("gear", 830, 400, 260, GOLD), text(790, 720, "service worker", 44, INK, HEAD)),
                    G(panel(1270, 320, 520, 500, GREEN), envelope(1370, 440, 320), icon("lock", 1465, 470, 130, "#1E9E66"),
                      text(1320, 690, "підписаний\nзашифрований запит", 40, INK, HEAD)))
    return f


def up(i, line, frac):
    return ([i], "up", line, frac)


def pop(i, line, frac):
    return ([i], "pop", line, frac)


INTRO = dict(
    lead=0.5, gap=0.9, tail=1.7, end=3.0, frames=intro_frames(),
    scenes=[
        ("a1", [1, 2], [up(2, 0, 0), up(3, 0, 0), pop(4, 0, .1), ([3], "press", 0, .7), pop(5, 1, .2)]),
        ("a2", [3, 4], [pop(2, 0, .05), pop(3, 0, .2), pop(4, 0, .35), pop(5, 1, .2), pop(6, 1, .4), pop(7, 1, .6)]),
        ("a3", [5, 6], [up(2, 0, 0), pop(3, 0, .45), up(4, 0, .1), ([5], "wipe", 0, .5), ([6], "wipe", 0, .7),
                        ([7], "wipe", 1, .1)]),
        ("a4", [7], [pop(2, 0, .2), pop(3, 0, .4), pop(4, 0, .6), pop(5, 0, .82)]),
        ("a5", [8], [up(2, 0, 0), ([5], "fly", 0, .1), ([5], "press", 0, .25), ([3], "wipe", 0, .35), ([4], "left", 0, .45)]),
        ("a6", [9, 10], [pop(2, 0, 0), pop(3, 1, 0), pop(4, 1, .6)]),
        ("a7", [11], [up(2, 0, 0), ([3], "left", 0, .5), ([4], "drop", 0, .75)]),
        ("a8", [12, 13], [up(2, 0, 0), pop(3, 0, .55), pop(4, 1, .25), pop(5, 1, .65)]),
    ],
    extra={"a1": [('tl.to("#SID-e3",{opacity:0,y:-40,duration:0.45,ease:"power2.in"},AT);', 0, .85)]},
    subs={
        1: ["Замовлення відправили,", "а вкладку з магазином уже <b class='r'>закрито</b>"],
        2: ["Як сайту повідомити про це?"],
        3: ["SSE, WebSockets і SignalR працюють,", "лише доки сторінка <b>відкрита</b>"],
        4: ["З'єднання <b class='r'>зникає</b> разом із вкладкою"],
        5: ["Web Push надсилає через посередника:", "<b>push service</b> виробника браузера"],
        6: ["Браузер сам тримає з ним зв'язок"],
        7: ["Учасників чотири: ваш сервер,", "push service, service worker і <b>підписка</b>"],
        8: ["Підписку видає браузер:", "це адреса <b>endpoint</b> і два ключі"],
        9: ["Ключі <b>VAPID</b> підтверджують,", "хто саме надсилає"],
        10: ["А ключі підписки <b class='n'>шифрують</b> вміст:", "push service його не прочитає"],
        11: ["Web Push потрібен для подій,", "коли сайт <b>не відкритий</b>:", "статус замовлення", "або відповідь у чаті"],
        12: ["Потрібна <b>згода</b> користувача,", "а доставку <b class='r'>ніхто не підтверджує</b>"],
        13: ["Тому важливе дублюйте", "<b class='n'>листом</b> або в самому застосунку"],
    },
    sfx=[("a1", 0, .85, "whoosh-card-flick"), ("a1", 1, .2, "ui-pop-in"), ("a2", 1, .2, "notify-error-soft"),
         ("a3", 0, .7, "whoosh-fast-light"), ("a4", 0, .2, "ui-pop-in"), ("a4", 0, .6, "ui-pop-in"),
         ("a5", 0, .25, "ui-click-crisp"), ("a5", 0, .45, "ui-pop-in"), ("a6", 1, .6, "ui-click-soft"),
         ("a7", 0, .5, "notify-success-soft"), ("a7", 0, .75, "notify-success-soft"), ("a8", 0, .55, "notify-error-soft"),
         ("a8", 1, .65, "ui-select-warm")],
)

CLOSED = dict(
    lead=0.5, gap=0.9, tail=1.7, end=3.0, frames=closed_frames(),
    scenes=[
        ("b1", [1, 2], [up(2, 0, 0), up(3, 0, 0), ([3], "press", 0, .35), up(4, 1, 0), pop(5, 1, .5)]),
        ("b2", [3], [pop(2, 0, 0), ([3], "wipe", 0, .4), ([4], "left", 0, .55)]),
        ("b3", [4, 5], [up(2, 0, 0), up(3, 0, 0), ([5], "fly", 0, .1), ([4], "wipe", 0, .55), pop(6, 1, .05)]),
        ("b4", [6, 7], [pop(2, 0, 0), ([3], "fly", 0, .1), pop(4, 0, .6), ([5], "drop", 1, .15)]),
        ("b5", [8], [up(2, 0, 0), up(3, 0, .15), ([4], "fly", 0, .25), pop(5, 0, .5), ([6], "drop", 0, .85)]),
        ("b6", [9], [pop(2, 0, .15), pop(3, 0, .35), pop(4, 0, .6)]),
    ],
    extra={
        "b1": [('tl.to("#SID-e3",{opacity:0,y:-40,duration:0.45,ease:"power2.in"},AT);', 0, .55)],
        "b3": [('tl.to("#SID-e5",{x:340,duration:1.4,ease:"power2.inOut"},AT);', 0, .65)],
        "b4": [('tl.to("#SID-e4 svg",{rotation:360,transformOrigin:"50% 50%",duration:2.5,ease:"none"},AT);', 0, .7)],
        "b5": [('tl.to("#SID-e5",{keyframes:{y:[0,-14,0]},duration:0.5,ease:"none"},AT);', 0, .75)],
    },
    subs={
        1: ["Вкладку <b class='r'>закрито</b>"],
        2: ["Як серверу повідомити про замовлення?"],
        3: ["Під час підписки браузер видав адресу", "у своєму <b>push service</b>"],
        4: ["Сервер шифрує повідомлення", "і надсилає туди звичайний <b>POST</b>"],
        5: ["201: <b class='n'>прийнято</b>,", "але ще не показано"],
        6: ["Браузер отримує повідомлення", "і будить <b>service worker</b>"],
        7: ["А той показує системне сповіщення"],
        8: ["Браузер вимкнули зовсім?", "Повідомлення чекає,", "доки не мине його <b>строк життя</b>"],
        9: ["Тож потрібні підписка, service worker", "і <b class='n'>підписаний зашифрований</b> запит"],
    },
    sfx=[("b1", 0, .55, "whoosh-card-flick"), ("b1", 1, .5, "ui-pop-in"), ("b2", 0, .55, "ui-pop-in"),
         ("b3", 0, .65, "whoosh-fast-light"), ("b3", 1, .05, "notify-success-soft"), ("b4", 0, .1, "whoosh-fast-light"),
         ("b4", 1, .15, "notify-success-soft"), ("b5", 0, .85, "notify-success-soft"), ("b6", 0, .15, "ui-click-soft"),
         ("b6", 0, .35, "ui-click-soft"), ("b6", 0, .6, "ui-click-soft")],
)

if __name__ == "__main__":
    for project, spec in (("webpush-07-intro", INTRO), ("webpush-07-closed-page", CLOSED)):
        p = ROOT / project
        shutil.copy(LOGO, p / "assets/logo.svg")
        for name in ("hyperframes.json", "package.json"):
            src = (ROOT / "amqp-14-topic-routing" / name).read_text()
            (p / name).write_text(src.replace("amqp-14-topic-routing", project))
        (p / "meta.json").write_text(f'{{"id": "{project}", "name": "{project}"}}\n')
        build(project, spec)
