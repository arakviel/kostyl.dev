"""Static storyboard boards for background-06-scope and background-06-lost-queue.

Run from tools/hyperframes: python3 aspnet-notifications/gen_bg06_boards.py
"""
import json
import shutil
from pathlib import Path

ROOT = Path(__file__).resolve().parent
LOGO = ROOT / "amqp-14-topic-routing/assets/logo.svg"

BLUE, GOLD, RED, GREEN, LAV, INK, MU = "#7C86D0", "#F2B230", "#FF4D6D", "#4ADE9A", "#AEB6E8", "#EDEFF7", "#8B90B0"
MONO = "font-family:'JetBrains Mono';"
HEAD = "font-family:'Outfit','Inter',sans-serif;font-weight:700;"


def box(x, y, w, h, style="", inner=""):
    return f'<div style="position:absolute;left:{x}px;top:{y}px;width:{w}px;height:{h}px;{style}">{inner}</div>'


def text(x, y, s, size=36, color=INK, font=MONO, extra=""):
    return (f'<div style="position:absolute;left:{x}px;top:{y}px;white-space:pre;line-height:1.3;'
            f'font-size:{size}px;color:{color};{font}{extra}">{s}</div>')


def svg(x, y, w, h, body, extra=""):
    return (f'<svg style="position:absolute;left:{x}px;top:{y}px;overflow:visible;{extra}" width="{w}" height="{h}" '
            f'viewBox="0 0 {w} {h}">{body}</svg>')


def span(color, s):
    return f'<span style="color:{color}">{s}</span>'


def header(title, tag, sub):
    return (f'<div style="position:absolute;left:96px;top:70px"><div style="display:flex;gap:28px;align-items:center">'
            f'<span style="{HEAD}font-size:72px;color:{INK}">{title}</span>'
            f'<span style="{HEAD}font-size:34px;color:#0A0B17;background:{GOLD};border-radius:10px;padding:6px 20px">{tag}</span>'
            f'</div><div style="{MONO}font-size:32px;color:{MU};margin-top:10px">{sub}</div></div>'
            f'<img src="assets/logo.svg" style="position:absolute;right:96px;top:84px;height:48px;opacity:.7" alt="">')


def caption(s):
    return (f'<div style="position:absolute;left:0;width:1920px;top:916px;display:flex;justify-content:center">'
            f'<span style="background:rgba(0,0,0,.88);border-radius:4px;padding:12px 28px;{HEAD}font-size:54px;'
            f'color:{INK};white-space:nowrap">{s}</span></div>')


# ---------- realistic objects ----------

def window(x, y, w, h, title, body="#0F1120", bar="#1B1E33"):
    dots = "".join(box(22 + i * 30, 21, 16, 16, f"border-radius:8px;background:{c}")
                   for i, c in enumerate(["#FF5F57", "#FEBC2E", "#28C840"]))
    return box(x, y, w, h, f"background:{body};border:1px solid rgba(255,255,255,.1);border-radius:20px;"
                           "box-shadow:0 30px 60px rgba(0,0,0,.45);overflow:hidden",
               box(0, 0, w, 58, f"background:{bar}", dots + text(128, 9, title, 30, MU)))


def laptop(x, y, w, h, inner):
    lid = box(x + 40, y, w - 80, h - 50, "background:#2B2F45;border-radius:26px 26px 6px 6px;"
                                          "box-shadow:0 30px 60px rgba(0,0,0,.45)")
    screen = box(x + 58, y + 18, w - 116, h - 82, "background:#0F1120;border-radius:10px;overflow:hidden", inner)
    cam = box(x + w // 2 - 5, y + 5, 10, 10, "border-radius:5px;background:#0A0B17")
    base = svg(x, y + h - 50, w, 40, f'<path d="M0 0H{w}L{w-26} 30Q{w-30} 34 {w-44} 34H44Q30 34 26 30Z" fill="#454A66"/>'
                                     f'<rect x="{w//2-80}" y="0" width="160" height="10" rx="5" fill="#2B2F45"/>')
    return lid + screen + cam + base


def rack(x, y, w, units=3, leds=(GREEN, GREEN, GREEN)):
    out = box(x, y, w, units * 68 + 28, "background:#171A2B;border:3px solid #3A3F5E;border-radius:14px;"
                                         "box-shadow:0 30px 60px rgba(0,0,0,.45)")
    for u in range(units):
        uy = y + 17 + u * 68
        out += box(x + 18, uy, w - 36, 56, "background:#242842;border-radius:6px;border-top:1px solid #4A5075")
        out += box(x + 36, uy + 20, 16, 16, f"border-radius:8px;background:{leds[u % len(leds)]}")
        out += box(x + 64, uy + 20, 16, 16, f"border-radius:8px;background:{BLUE}")
        for i in range(12):
            out += box(x + w - 260 + i * 18, uy + 12, 8, 32, "background:#11131F;border-radius:3px")
    return out


def database(x, y, w, h, color=BLUE, label=""):
    ry = 26
    body = (f'<path d="M0 {ry}V{h-ry}C0 {h-ry+34} {w} {h-ry+34} {w} {h-ry}V{ry}" fill="#1B1F38" stroke="{color}" stroke-width="4"/>'
            f'<ellipse cx="{w/2}" cy="{ry}" rx="{w/2}" ry="{ry}" fill="#272C4D" stroke="{color}" stroke-width="4"/>')
    for k in (0.42, 0.66):
        body += f'<path d="M0 {h*k}C0 {h*k+32} {w} {h*k+32} {w} {h*k}" fill="none" stroke="{color}" stroke-width="3" opacity=".6"/>'
    out = svg(x, y, w, h, body)
    if label:
        out += box(x, y + h + 18, w, 40, "", f'<div style="text-align:center;{MONO}font-size:32px;color:{MU}">{label}</div>')
    return out


def envelope(x, y, w, color="#FBFAF6", line="#8F8B80", opacity=1.0, rot=0):
    h = w * 0.62
    return svg(x, y, w, int(h),
               f'<rect width="{w}" height="{h}" rx="6" fill="{color}"/>'
               f'<path d="M3 {h-3}L{w*.4} {h*.5}M{w-3} {h-3}L{w*.6} {h*.5}M3 4L{w/2} {h*.64}L{w-3} 4" stroke="{line}" '
               f'stroke-width="3" fill="none" stroke-linejoin="round"/>', f"opacity:{opacity};transform:rotate({rot}deg)")


def check(x, y, r, ok=True):
    c = GREEN if ok else RED
    path = (f"M{r*.5} {r*1.05}L{r*.85} {r*1.4}L{r*1.5} {r*.65}" if ok
            else f"M{r*.6} {r*.6}L{r*1.4} {r*1.4}M{r*1.4} {r*.6}L{r*.6} {r*1.4}")
    return svg(x, y, 2 * r, 2 * r, f'<circle cx="{r}" cy="{r}" r="{r}" fill="{c}"/><path d="{path}" stroke="#0A0B17" '
                                   f'stroke-width="{r*.22}" fill="none" stroke-linecap="round" stroke-linejoin="round"/>')


def toggle(x, y, on):
    bg = GREEN if on else "#3A3F5E"
    return box(x, y, 168, 84, f"background:{bg};border-radius:42px",
               box(90 if on else 6, 6, 72, 72, f"background:{INK};border-radius:36px;box-shadow:0 6px 14px rgba(0,0,0,.4)"))


def card(x, y, w, h, title, sub, color=BLUE, opacity=1.0):
    """Object card: an instance of a service, drawn as an ID badge with a chip."""
    return box(x, y, w, h, f"background:#FBFAF6;border-radius:14px;box-shadow:0 18px 36px rgba(0,0,0,.45);opacity:{opacity}",
               box(0, 0, w, 14, f"background:{color};border-radius:14px 14px 0 0")
               + box(22, 36, 54, 42, "background:#E9C46A;border-radius:8px;border:2px solid #B8923E")
               + text(94, 36, title, 32, "#1D1D26", extra="font-weight:700;")
               + text(22, 94, sub, 32, "#55566A"))


def keycap(x, y, w, label, pressed=False):
    dy = 10 if pressed else 0
    edge = box(x, y + 18, w, 140, "background:#1A1D30;border-radius:22px;box-shadow:0 24px 40px rgba(0,0,0,.5)")
    top = box(x + 4, y + dy, w - 8, 134, f"background:#2E3352;border:3px solid {GOLD if pressed else '#565C85'};border-radius:20px",
              f'<div style="{MONO}font-size:56px;font-weight:700;color:{INK};text-align:center;line-height:128px">{label}</div>')
    return edge + top


def ram(x, y, w, h):
    out = box(x, y, w, h, "background:#14503A;border-radius:10px;border:2px solid #2E8B64")
    for i in range(int((w - 40) // 22)):
        out += box(x + 24 + i * 22, y + h - 2, 12, 24, f"background:{GOLD};border-radius:0 0 3px 3px")
    return out


# ---------- scope video ----------

def code(x, y, rows, dim=(), hl=(), size=34, lh=52):
    out = ""
    for i, (num, line) in enumerate(rows):
        yy = y + i * lh
        if num in hl:
            out += box(x, yy - 2, 1130, lh, "background:#1F3F5E")
        op = "opacity:.35;" if num in dim else ""
        out += text(x + 24, yy, str(num), size, "#9A9A9A", extra=op)
        out += text(x + 104, yy, line, size, "#D4D4D4", extra=op)
    return out


KW = lambda s: span("#569CD6", s)
TY = lambda s: span("#4EC9B0", s)
FN = lambda s: span("#DCDCAA", s)
VAR = lambda s: span("#9CDCFE", s)
CTL = lambda s: span("#C586C0", s)


def scope_boards():
    b = []
    sub = "singleton і scoped у фоновому сервісі"

    # 1 hook
    dev = (text(28, 22, f"{span(GREEN,'$')} dotnet run scoped.cs", 32) +
           text(28, 100, "Unhandled exception.", 36, RED) +
           text(28, 160, "Cannot consume scoped\nservice 'Repository'\nfrom singleton", 38, RED, extra="font-weight:700;"))
    f = header("Один код, два результати", "scope", sub)
    f += text(96, 262, "Development", 40, LAV, HEAD) + laptop(96, 330, 840, 520, dev)
    f += text(1024, 262, "Production", 40, BLUE, HEAD) + window(1024, 330, 800, 220, "terminal")
    f += text(1056, 420, f"{span(GREEN,'$')} dotnet run scoped.cs", 32)
    f += text(1056, 480, "Worker отримав Repository", 38, GREEN)
    f += rack(1024, 590, 800)
    f += caption(f"Локально <b style='color:{RED}'>падає</b>, на сервері <b style='color:{GREEN}'>запускається</b>")
    b.append(("s1-hook", f))

    # 2 tension
    rows = [(17, f"builder.Services.{FN('AddScoped')}&lt;{TY('Repository')}&gt;();"),
            (18, f"builder.Services.{FN('AddHostedService')}&lt;{TY('Worker')}&gt;();"),
            (28, f"{KW('public class')} {TY('Repository')};"),
            (29, ""),
            (30, f"{KW('public class')} {TY('Worker')}({TY('Repository')} {VAR('repository')})"),
            (31, f"    : {TY('BackgroundService')}")]
    f = header("Репозиторій у конструктор", "scoped.cs", sub)
    f += window(96, 262, 1180, 560, "scoped.cs", "#1E1E1E", "#252526")
    f += code(120, 360, rows, dim=(18, 28, 29), hl=(30,), size=32, lh=62)
    f += card(1360, 330, 440, 160, "Repository", "scoped")
    f += card(1360, 600, 440, 160, "Worker", "singleton", GOLD)
    f += svg(1560, 500, 40, 90, f'<path d="M20 90V12M6 28L20 8L34 28" stroke="{RED}" stroke-width="6" fill="none"/>')
    f += caption(f"<b style='color:{GOLD}'>scoped</b>-репозиторій у фоновому сервісі")
    b.append(("s2-tension", f))

    # 3 reveal: switches
    f = header("Хто перевіряє scope?", "причина", "ASPNETCORE_ENVIRONMENT")
    for x, name, on, note, col in [(96, "Development", True, "помилка на старті", RED),
                                   (1000, "Production", False, "перевірки немає", GOLD)]:
        f += box(x, 300, 824, 500, "background:#0F1120;border:1px solid rgba(255,255,255,.1);border-radius:24px;"
                                   "box-shadow:0 30px 60px rgba(0,0,0,.45)")
        f += text(x + 60, 350, name, 54, INK, HEAD) + text(x + 60, 480, "перевірка scope", 36, MU)
        f += toggle(x + 596, 460, on)
        f += text(x + 60, 640, note, 40, col)
        f += check(x + 668, 628, 40, ok=False) if on else svg(x + 668, 628, 80, 80,
             f'<path d="M40 6L78 72H2Z" fill="{GOLD}"/><rect x="36" y="28" width="8" height="24" rx="4" fill="#0A0B17"/><circle cx="40" cy="62" r="5" fill="#0A0B17"/>')
    f += caption(f"Перевірка увімкнена лише в <b style='color:{GOLD}'>Development</b>")
    b.append(("s3-reveal", f))

    # 4 reveal: one object forever
    f = header("Один об'єкт назавжди", "Production", "DbContext живе, доки живе застосунок")
    f += database(1520, 400, 220, 300, label="SQLite")
    f += card(700, 300, 460, 160, "DbContext", "один на все", RED)
    for i in range(11):
        yy = 780 - i * 28
        rot = [(-5), 4, -2, 6, -4][i % 5]
        f += box(740 + (i % 3) * 16, yy - 40, 360, 52, f"background:#FBFAF6;border:1px solid #B9B6AC;border-radius:6px;"
                 f"transform:rotate({rot}deg);box-shadow:0 6px 12px rgba(0,0,0,.35)",
                 box(24, 18, 220, 8, "background:#9A97A8;border-radius:4px") + box(260, 18, 60, 8, f"background:{BLUE};border-radius:4px"))
    f += text(96, 420, "відстежені\nсутності\nнакопичуються", 44, GOLD, HEAD)
    f += text(96, 660, "дані\nзастарівають", 44, RED, HEAD)
    f += svg(1180, 520, 320, 40, f'<path d="M0 20H310M290 6L314 20L290 34" stroke="#6C7399" stroke-width="4" fill="none"/>')
    f += caption(f"Накопичені сутності й <b style='color:{RED}'>застарілі дані</b>")
    b.append(("s4-forever", f))

    # 5 proof
    f = header("Scope на кожну ітерацію", "рішення", "scopeFactory.CreateAsyncScope()")
    for i, guid in enumerate(["a1f3…", "7c0e…", "e94b…"]):
        x = 96 + i * 590
        f += box(x, 290, 548, 360, f"border:4px solid {BLUE};border-radius:28px;background:rgba(124,134,208,.1)")
        f += text(x + 36, 316, f"scope {i+1}", 36, BLUE)
        f += card(x + 54, 420, 440, 160, "Repository", f"Id: {guid}", GREEN)
    f += window(96, 690, 1100, 190, "dotnet run scoped-fixed.cs")
    f += text(128, 780, "Різних екземплярів: 3", 54, GREEN, extra="font-weight:700;")
    f += text(1250, 770, "Id — умовні", 32, MU)
    f += caption(f"Три ітерації, <b style='color:{GREEN}'>три різні</b> екземпляри")
    b.append(("s5-proof", f))

    # 6 payoff
    f = header("Кінець блоку", "await using", "scope і все, що в ньому, звільняються")
    for i in range(3):
        x = 96 + i * 590
        done = i < 2
        col = "#4A5075" if done else BLUE
        f += box(x, 330, 548, 400, f"border:4px {'dashed' if done else 'solid'} {col};border-radius:28px;background:rgba(124,134,208,.05)")
        f += text(x + 36, 356, f"scope {i+1}", 36, col)
        f += card(x + 54, 480, 440, 160, "DbContext", "звільнено" if done else "працює", "#6C7399" if done else GREEN, .35 if done else 1)
        if done:
            f += check(x + 460, 346, 34)
    f += caption(f"Контекст живе <b style='color:{GOLD}'>одну ітерацію</b>")
    b.append(("s6-payoff", f))

    # 7 claim
    f = header("Що брати в конструктор", "правило", "фоновий сервіс = singleton")
    f += rack(96, 420, 640)
    f += text(96, 680, "Worker : BackgroundService", 36, MU)
    f += card(1040, 300, 640, 190, "IServiceScopeFactory", "створює scope", GREEN) + check(1714, 360, 44)
    f += card(1040, 620, 640, 190, "DbContext", "напряму не брати", RED) + check(1714, 680, 44, ok=False)
    f += svg(760, 380, 260, 360, f'<path d="M0 140H130V20H252" stroke="{GREEN}" stroke-width="6" fill="none"/>'
             f'<path d="M0 180H130V340H252" stroke="{RED}" stroke-width="6" fill="none" stroke-dasharray="14 12"/>')
    f += caption(f"Singleton бере <b style='color:{GREEN}'>фабрику</b>, а не DbContext")
    b.append(("s7-claim", f))
    return b


# ---------- lost queue video ----------

def lost_boards():
    b = []

    # 1 hook: API client
    f = header("Відповідь за мілісекунди", "202", "30 одержувачів, одна розсилка")
    f += window(96, 262, 1728, 600, "API client")
    f += box(128, 344, 150, 76, f"background:{GREEN};border-radius:10px", text(26, 14, "POST", 36, "#0A0B17", extra="font-weight:700;"))
    f += box(296, 344, 1220, 76, "background:#171A30;border:2px solid #3A3F5E;border-radius:10px", text(24, 14, "/notifications/bulk-async", 36))
    f += box(1540, 344, 252, 76, f"background:{BLUE};border-radius:10px", text(60, 14, "▶ Send", 36, "#0A0B17", extra="font-weight:700;"))
    f += text(150, 470, "{\n  \"userIds\": [1, 2, 3, … 30],\n  \"type\": \"system\",\n  \"message\": \"Технічні роботи\"\n}", 36, "#D4D4D4")
    f += box(1010, 460, 782, 360, "background:#171A30;border-radius:16px")
    f += text(1056, 500, "202 Accepted", 76, GREEN, extra="font-weight:700;")
    f += text(1056, 660, "{ \"queued\": 30 }", 48, INK)
    f += caption(f"30 нотифікацій, відповідь <b style='color:{GREEN}'>202</b>")
    b.append(("q1-hook", f))

    def process(label="процес застосунку"):
        return window(96, 262, 1728, 600, label)

    # 2 tension: queue in RAM + worker
    f = header("Задачі стали в чергу", "Channel&lt;T&gt;", "фоновий сервіс бере по одній")
    f += process()
    f += ram(140, 430, 1060, 300) + text(164, 346, "пам'ять процесу", 36, GREEN)
    for i in range(30):
        f += envelope(176 + (i % 10) * 100, 462 + (i // 10) * 82, 82)
    f += rack(1360, 470, 420, units=2)
    f += envelope(1240, 520, 96)
    f += text(1360, 380, "BackgroundService", 36, BLUE) + text(1470, 660, "500 мс", 48, GOLD)
    f += caption(f"Фоновий сервіс бере їх <b style='color:{GOLD}'>по одній</b>")
    b.append(("q2-queue", f))

    # 3 reveal: Ctrl+C
    f = header("Застосунок зупиняють", "Ctrl+C", "коректна зупинка, не аварія")
    f += keycap(540, 360, 300, "Ctrl", True) + text(902, 400, "+", 80, MU) + keycap(1020, 360, 200, "C", True)
    f += window(460, 600, 1000, 240, "terminal")
    f += text(500, 700, "Application is shutting down...", 44, GOLD)
    f += caption(f"Це звичайна зупинка, <b style='color:{GOLD}'>не аварія</b>")
    b.append(("q3-ctrlc", f))

    # 4 proof
    f = header("Що лишилось від 30", "лог", "Ctrl+C через 3 секунди")
    for i in range(30):
        x, y = 176 + (i % 10) * 160, 270 + (i // 10) * 116
        if i < 5:
            f += envelope(x, y, 120) + check(x + 88, y - 12, 24)
        elif i == 5:
            f += envelope(x, y, 120, GOLD, "#7A5610", rot=-8)
        else:
            f += envelope(x, y, 120, "#5A2233", RED, .9, rot=(i % 3 - 1) * 5)
    f += text(176, 625, "5 виконано", 40, GREEN, HEAD) + text(480, 625, "1 перервано", 40, GOLD, HEAD) + text(820, 625, "24 зникли", 40, RED, HEAD)
    f += window(96, 700, 1728, 190, "лог застосунку")
    f += text(128, 780, f"{span(GOLD,'warn:')} Втрачено задач із черги: 24", 54, INK, extra="font-weight:700;")
    b.append(("q4-proof", f))

    # 5 claim: receipt
    f = header("202 — це квитанція", "статус", "відповідь уже надіслана, її не змінити")
    f += box(640, 270, 640, 590, "background:#FBFAF6;border-radius:8px;box-shadow:0 30px 60px rgba(0,0,0,.5);transform:rotate(-2deg)",
             text(60, 50, "HTTP/1.1 202", 48, "#1D1D26", extra="font-weight:700;")
             + box(60, 140, 520, 4, "background:#D8D4C8")
             + text(60, 180, "задач: 30", 40, "#55566A")
             + box(60, 270, 500, 110, "border:8px solid #1E9E66;border-radius:14px;transform:rotate(-6deg)",
                   text(62, 18, "ПРИЙНЯТО", 54, "#1E9E66", extra="font-weight:700;"))
             + box(60, 440, 500, 100, "border:4px dashed #B9B6AC;border-radius:14px",
                   text(100, 16, "виконано: ?", 48, "#B23A50")))
    f += caption(f"<b style='color:{GOLD}'>Прийнято</b> не означає <b style='color:{RED}'>виконано</b>")
    b.append(("q5-claim", f))

    # 6 payoff: queue outside process
    f = header("Черга поза процесом", "надійність", "перезапуск не стирає задачі")
    f += window(96, 330, 640, 450, "процес API")
    f += rack(150, 450, 530)
    f += database(1000, 380, 300, 340, GREEN, "база")
    f += box(1430, 420, 394, 280, f"background:#171A30;border:4px solid {GREEN};border-radius:24px")
    for i in range(3):
        f += envelope(1462 + i * 112, 520, 96)
        f += envelope(1030 + i * 82, 540, 66)
    f += text(1540, 738, "broker", 32, MU)
    f += svg(760, 520, 220, 40, f'<path d="M0 20H210M190 6L214 20L190 34" stroke="{GREEN}" stroke-width="6" fill="none"/>')
    f += text(1320, 530, "або", 36, MU)
    f += caption(f"Важливі задачі — <b style='color:{GREEN}'>в базу або broker</b>")
    b.append(("q6-payoff", f))
    return b


BG = ("radial-gradient(900px 520px at 50% 6%,rgba(242,178,48,.12),transparent 70%),"
      "radial-gradient(860px 620px at 90% 92%,rgba(255,77,109,.17),transparent 70%),"
      "radial-gradient(960px 640px at 12% 90%,rgba(79,90,147,.2),transparent 70%),#0A0B17")


def write(project, frames):
    p = ROOT / project
    (p / "boards/assets").mkdir(parents=True, exist_ok=True)
    (p / "assets").mkdir(exist_ok=True)
    shutil.copy(LOGO, p / "boards/assets/logo.svg")
    shutil.copy(LOGO, p / "assets/logo.svg")
    clips = "".join(f'<div id="{i}" class="clip" data-start="{n}" data-duration="1" data-track-index="1">{h}</div>\n'
                    for n, (i, h) in enumerate(frames))
    (p / "boards/index.html").write_text(
        f'<!doctype html>\n<html lang="uk"><head><meta charset="UTF-8"><meta name="viewport" content="width=1920, height=1080">'
        f'<style>*{{margin:0;padding:0;box-sizing:border-box}}html,body,#root{{width:1920px;height:1080px;overflow:hidden;background:#0A0B17}}'
        f'#root{{position:relative}}.clip{{position:absolute;inset:0;background:{BG}}}</style></head><body>\n'
        f'<div id="root" data-composition-id="main" data-start="0" data-duration="{len(frames)}" data-width="1920" data-height="1080">\n'
        f'{clips}</div>\n</body></html>\n', encoding="utf-8")
    (p / "meta.json").write_text(json.dumps({"id": project, "name": project}) + "\n")
    shutil.copy(ROOT / "amqp-14-topic-routing/hyperframes.json", p / "hyperframes.json")
    pkg = (ROOT / "amqp-14-topic-routing/package.json").read_text().replace("amqp-14-topic-routing", project)
    (p / "package.json").write_text(pkg)


if __name__ == "__main__":
    write("background-06-scope", scope_boards())
    write("background-06-lost-queue", lost_boards())
