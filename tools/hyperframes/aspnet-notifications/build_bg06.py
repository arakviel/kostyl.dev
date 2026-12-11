"""Animated compositions for background-06-scope / background-06-lost-queue.

Reuses the approved storyboard frames (gen_bg06_boards.py) element by element, adds motion,
voice-over subtitles, SFX and the root index.html.
Run from tools/hyperframes: python3 aspnet-notifications/build_bg06.py
"""
import re
import shutil
import subprocess
from pathlib import Path

import gen_bg06_boards as g
from split_frames import split

ROOT = Path(__file__).resolve().parent
SFX = Path("/Users/arakviel/Work/media-assets/sfx")
GSAP = '<script src="https://cdn.jsdelivr.net/npm/gsap@3.14.2/dist/gsap.min.js"></script>'
GOLD, RED, GREEN = "g", "r", "n"


def dur(path):
    return float(subprocess.check_output(["ffprobe", "-v", "error", "-show_entries", "format=duration",
                                          "-of", "csv=p=0", str(path)]))


def r(a, b):
    return list(range(a, b + 1))


def origin(el):
    """Centre of an element, from its inline style."""
    def px(name, default=0):
        m = re.search(rf"[;\"]{name}:(-?[\d.]+)px", el)
        return float(m.group(1)) if m else default
    return f"{px('left') + px('width', 100) / 2:.0f}px {px('top') + px('height', 60) / 2:.0f}px"


def chars(el):
    """Wrap every visible character in a span so it can be typed."""
    parts = re.split(r"(<[^>]+>)", el)
    return "".join(p if p.startswith("<") else
                   re.sub(r"(&[a-z]+;|[^\n])", r'<i class="ch" style="font-style:normal">\1</i>', p) for p in parts)


def words(header):
    def wrap(m):
        return m.group(1) + " ".join(f'<span class="w" style="display:inline-block">{w}</span>'
                                     for w in m.group(2).split(" ")) + "</span>"
    return re.sub(r'(<span style="[^"]*font-size:72px[^"]*">)(.*?)</span>', wrap, header, count=1)


# ---------- scene specs: (indices, kind, line, fraction[, arg]) ----------
# line = index of the voice line inside the scene, fraction = position inside that line

SCOPE = dict(
    frames={n.split("-")[0]: h for n, h in g.scope_boards()},
    scenes=[
        ("s2", [1], [
            (r(2, 2), "up", 0, 0.0), (r(3, 10), "up", 0, 0.05), ([16, 17], "pop", 0, 0.3),
            ([11], "wipe", 0, 0.55), ([12, 13, 14, 15], "up", 0, 0.2), ([18], "up", 0, 0.7),
        ]),
        ("s1", [2, 3], [
            ([2, 3, 5, 6], "up", 0, 0.0), ([7, 8] + r(11, 56), "up", 0, 0.1),
            ([4], "type", 0, 0.0), ([9], "type", 0, 0.1),
            ([5], "none", 0, 0.0), ([4], "shake", 0, 0.9), ([10], "up", 1, 0.45),
        ]),
        ("s3", [4], [
            ([2, 3, 4, 5, 8, 9, 10, 11], "up", 0, 0.0),
            ([6, 7], "pop", 0, 0.55), ([12, 13], "pop", 0, 0.85),
        ]),
        ("s4", [5, 6], [
            ([4], "up", 0, 0.0), ([2, 3, 18], "up", 0, 0.35),
            (r(5, 15), "drop", 0, 0.3), ([16], "left", 1, 0.2), ([17], "left", 1, 0.65),
        ]),
        ("s5", [7, 8], [
            ([2, 3, 4], "pop", 0, 0.35), ([5, 6, 7], "pop", 0, 0.6), ([8, 9, 10], "pop", 0, 0.82),
            ([11], "up", 1, 0.0), ([12], "type", 1, 0.2), ([13], "up", 1, 0.6),
        ]),
        ("s6", [9], [
            (r(2, 4) + r(6, 8) + r(10, 12), "up", 0, 0.0), ([5], "pop", 0, 0.35), ([9], "pop", 0, 0.55),
        ]),
        ("s7", [10], [
            (r(2, 48), "up", 0, 0.0), ([53], "wipe", 0, 0.1), ([49, 50], "pop", 0, 0.3), ([51, 52], "pop", 0, 0.7),
        ]),
    ],
    subs={
        1: ["Передамо <b>scoped</b>-репозиторій", "у конструктор фонового сервісу"],
        2: ["У Development застосунок <b class='r'>падає</b>"],
        3: ["У Production <b class='n'>запускається</b>"],
        4: ["Причина: перевірку <b>scope</b>", "увімкнено лише в <b>Development</b>"],
        5: ["Без неї один об'єкт живе стільки,", "скільки <b>застосунок</b>"],
        6: ["Для DbContext це накопичені сутності", "й <b class='r'>застарілі дані</b>"],
        7: ["Тому сервіс бере <b>фабрику</b>", "і на кожну ітерацію створює scope"],
        8: ["Три ітерації, <b class='n'>три різні</b> екземпляри"],
        9: ["Після ітерації scope <b>звільняється</b>", "разом із контекстом"],
        10: ["Тож singleton бере <b class='n'>фабрику</b>,", "а не DbContext"],
    },
    sfx=[("s2", 0, 0.55, "ui-select-warm"), ("s1", 0, 0.0, "typing-mech-short"), ("s1", 0, 0.9, "notify-error-soft"),
         ("s1", 1, 0.45, "notify-success-soft"), ("s3", 0, 0.55, "ui-click-crisp"), ("s3", 0, 0.85, "ui-click-soft"),
         ("s4", 0, 0.3, "whoosh-card-flick"), ("s4", 1, 0.65, "notify-error-soft"), ("s5", 0, 0.35, "ui-pop-in"),
         ("s5", 0, 0.6, "ui-pop-in"), ("s5", 0, 0.82, "ui-pop-in"), ("s5", 1, 0.2, "typing-mech-short"),
         ("s6", 0, 0.35, "ui-click-soft"), ("s6", 0, 0.55, "ui-click-soft"), ("s7", 0, 0.3, "notify-success-soft"),
         ("s7", 0, 0.7, "notify-error-soft")],
)

BROKER_ENV, DB_ENV = [52, 54, 56], [53, 55, 57]

LOST = dict(
    frames={n.split("-")[0]: h for n, h in g.lost_boards()},
    scenes=[
        ("q1", [1], [
            (r(2, 6), "up", 0, 0.0), ([6], "type", 0, 0.05), ([5], "press", 0, 0.5), ([7, 8, 9], "pop", 0, 0.75),
        ]),
        ("q2", [2], [
            ([2] + r(3, 50), "up", 0, 0.0), (r(51, 80), "drop", 0, 0.05), (r(81, 111) + [113], "up", 0, 0.4),
            ([112], "fly", 0, 0.6), ([114], "pop", 0, 0.9),
        ]),
        ("q3", [3, 4], [
            ([2, 3, 4, 5, 6], "up", 0, 0.0), ([2, 3], "press", 0, 0.55), ([5, 6], "press", 0, 0.62),
            ([7], "up", 0, 0.6), ([8], "type", 0, 0.7),
        ]),
        ("q4", [5, 6], [
            (r(2, 36), "pop", 0, 0.0), (r(2, 11), "pulse", 0, 0.22), ([12], "pulse", 0, 0.42), ([37], "up", 0, 0.2),
            ([38], "up", 0, 0.42), ([39], "up", 0, 0.6), (r(13, 36), "gone", 1, 0.45), ([40], "up", 1, 0.0),
            ([41], "type", 1, 0.1),
        ]),
        ("q5", [7], [([2], "pop", 0, 0.0)]),
        ("q6", [8], [
            (r(2, 48), "up", 0, 0.0), ([49, 50], "up", 0, 0.45), ([51, 58, 60], "up", 0, 0.75),
            ([59], "wipe", 0, 0.4), (DB_ENV, "fly", 0, 0.55), (BROKER_ENV, "fly", 0, 0.85),
        ]),
    ],
    subs={
        1: ["Клієнт замовив <b>30</b> нотифікацій", "і за мить отримав <b class='n'>202</b>"],
        2: ["Задачі стали в <b>чергу</b>,", "фоновий сервіс бере їх по одній"],
        3: ["Через 3 секунди застосунок <b>зупиняють</b>"],
        4: ["Це звичайна зупинка, <b>не аварія</b>"],
        5: ["<b class='n'>5</b> задач виконано, <b>1</b> перервано,", "<b class='r'>24</b> чекали своєї черги"],
        6: ["Вони лежали лише в <b>пам'яті</b>", "й <b class='r'>зникли</b> разом із процесом"],
        7: ["202 означає <b>«прийнято»</b>,", "а не <b class='r'>«виконано»</b>"],
        8: ["Якщо задачу не можна втратити,", "чергу виносять у <b class='n'>базу або broker</b>"],
    },
    sfx=[("q1", 0, 0.5, "ui-click-crisp"), ("q1", 0, 0.75, "notify-success-soft"), ("q2", 0, 0.05, "whoosh-card-flick"),
         ("q2", 0, 0.6, "whoosh-fast-light"), ("q3", 0, 0.55, "ui-click-crisp"), ("q3", 0, 0.62, "ui-click-crisp"),
         ("q3", 0, 0.7, "typing-mech-short"), ("q4", 0, 0.22, "notify-success-soft"), ("q4", 1, 0.45, "impact-sub-soft"),
         ("q4", 1, 0.1, "typing-mech-short"), ("q5", 0, 0.0, "ui-pop-in"), ("q6", 0, 0.55, "whoosh-fast-light"),
         ("q6", 0, 0.85, "whoosh-fast-light")],
)


def tween(sel, kind, at, el):
    t = f"{at:.3f}"
    o = origin(el)
    ft = lambda a, b: f'tl.fromTo("{sel}",{a},{b},{t});'
    if kind == "up":
        return ft("{opacity:0,y:22}", '{opacity:1,y:0,duration:.45,ease:"expo.out",stagger:.012}')
    if kind == "left":
        return ft("{opacity:0,x:-30}", '{opacity:1,x:0,duration:.5,ease:"expo.out"}')
    if kind == "pop":
        return ft("{opacity:0,scale:.95}",
                  f'{{opacity:1,scale:1,transformOrigin:"{o}",duration:.4,ease:"back.out(1.7)",stagger:.012}}')
    if kind == "drop":
        return ft("{opacity:0,y:-60}", '{opacity:1,y:0,duration:.45,ease:"expo.out",stagger:.05}')
    if kind == "fly":
        return ft("{opacity:0,x:-170}", '{opacity:1,x:0,duration:.9,ease:"expo.out",stagger:.07}')
    if kind == "wipe":
        return ft("{opacity:0,scaleX:0}",
                  f'{{opacity:1,scaleX:1,transformOrigin:"{o.split()[0] if False else left(el)} 0px",duration:.4,ease:"expo.out"}}')
    if kind == "type":
        return f'tl.fromTo("{sel} .ch",{{opacity:0}},{{opacity:1,duration:.01,stagger:.028}},{t});'
    if kind == "shake":
        return f'tl.to("{sel}",{{keyframes:{{x:[0,-9,9,-6,6,0]}},duration:.3,ease:"none"}},{t});'
    if kind == "press":
        return f'tl.to("{sel}",{{keyframes:{{y:[0,10,0]}},duration:.28,ease:"none"}},{t});'
    if kind == "pulse":
        return (f'tl.to("{sel}",{{keyframes:{{y:[0,-12,0]}},duration:.4,ease:"none",stagger:.05}},{t});')
    if kind == "gone":
        return f'tl.to("{sel}",{{opacity:.28,y:26,duration:.8,ease:"power2.in",stagger:.025}},{t});'
    raise ValueError(kind)


def left(el):
    m = re.search(r"[;\"]left:(-?[\d.]+)px", el)
    return f"{m.group(1)}px" if m else "0px"


def build(project, spec):
    p = ROOT / project
    (p / "compositions").mkdir(exist_ok=True)
    (p / "assets/sfx").mkdir(parents=True, exist_ok=True)
    shutil.rmtree(p / "assets/music", ignore_errors=True)
    for f in (p / "assets/sfx").iterdir():
        f.unlink()

    t0, hosts, audios, subs, scene_lines = 0.0, [], [], [], {}
    for n, (frame, lines, anims) in enumerate(spec["scenes"]):
        sid = f"s{n + 1}"
        last = n == len(spec["scenes"]) - 1
        cursor, marks = 0.3 if n == 0 else spec.get("lead", 0.4), []
        for ln in lines:
            d = dur(p / f"assets/vo/l{ln}.wav")
            marks.append((t0 + cursor, d, ln))
            cursor += d + spec.get("gap", 0.3)
        length = round(cursor - spec.get("gap", 0.3) + (spec.get("end", 2.2) if last else spec.get("tail", 1.0)), 2)
        scene_lines[frame] = (t0, marks)

        els = split(spec["frames"][frame])
        els[0] = words(els[0])
        for idx, kind, _, _ in anims:
            if kind == "type":
                for i in idx:
                    els[i] = chars(els[i])
        animated = {i for idx, kind, _, _ in anims if kind in ("up", "pop", "drop", "fly", "left", "wipe", "none")
                    for i in idx}
        typed_only = {i for idx, kind, _, _ in anims if kind == "type" for i in idx}
        html, js = [], []
        for i, el in enumerate(els):
            if i == 1 or "top:916px" in el:  # root logo; board caption gives way to VO subtitles
                continue
            html.append(f'<div id="{sid}-e{i}" class="g">{el}</div>')
            if i and i not in animated and i not in typed_only:
                js.append(f'tl.fromTo("#{sid}-e{i}",{{opacity:0}},{{opacity:1,duration:.3}},0.1);')
        js.append(f'tl.fromTo("#{sid}-e0 .w",{{opacity:0,y:8,filter:"blur(6px)"}},{{opacity:1,y:0,filter:"blur(0px)",'
                  f'duration:.22,stagger:.06,ease:"expo.out"}},{0 if n == 0 else 0.05});')
        if n == 0:  # first frame is the social poster: title visible at t=0
            js.pop()
        for idx, kind, line, frac in anims:
            if kind == "none":
                continue
            start, d, _ = marks[line]
            at = max(0.0, start - t0 + frac * d - (0.4 if frac == 0 else 0.0))
            if n == 0 and kind == "up" and line == 0 and frac < 0.1:
                continue  # main object is already on screen at t=0 (social poster)
            sel = ",".join(f"#{sid}-e{i}" for i in idx)
            if kind == "type":
                sel_chars = ",".join(f"#{sid}-e{i} .ch" for i in idx)
                js.append(f'tl.fromTo("{sel_chars}",{{opacity:0}},{{opacity:1,duration:.01,stagger:.028}},{at:.3f});')
            else:
                js.append(tween(sel, kind, at, els[idx[0]]))
        if frame == "q5":  # the receipt gets stamped, then the open question appears
            start, d, _ = marks[0]
            for child, frac in ((4, 0.3), (5, 0.75)):
                js.append(f'tl.fromTo("#{sid}-e2>div>div:nth-child({child})",{{opacity:0,scale:1.35}},'
                          f'{{opacity:1,scale:1,duration:.35,ease:"expo.out"}},{start - t0 + frac * d:.3f});')
        for code, ln, frac in spec.get("extra", {}).get(frame, []):
            start, d, _ = marks[ln]
            js.append(code.replace("SID", sid).replace("AT", f"{start - t0 + frac * d:.3f}"))
        out = 0.5 if last else 0.22
        js.append(f'tl.fromTo("#{sid}-cam",{{scale:1}},{{scale:1.022,transformOrigin:"50% 52%",duration:{length},ease:"none"}},0);')
        js.append(f'tl.to("#{sid}-all",{{opacity:0,filter:"blur(8px)",duration:{out},ease:"power2.in"}},{length - out:.3f});')

        (p / f"compositions/{sid}.html").write_text(
            f'<template>\n<style>#{sid}-root{{position:relative;width:1920px;height:1080px;overflow:hidden}}\n'
            f'#{sid}-root *{{margin:0;padding:0;box-sizing:border-box}}#{sid}-root .g{{position:absolute;left:0;top:0;width:1920px;height:1080px}}</style>\n'
            f'<div id="{sid}-root" data-composition-id="{sid}" data-width="1920" data-height="1080" data-duration="{length}">\n'
            f'<div id="{sid}-all" class="g"><div id="{sid}-cam" class="g">\n' + "\n".join(html) +
            f'\n</div></div></div>\n{GSAP}\n<script>(function(){{const tl=gsap.timeline({{paused:true}});\n' + "\n".join(js) +
            f'\nwindow.__timelines=window.__timelines||{{}};window.__timelines["{sid}"]=tl;}})();</script>\n</template>\n',
            encoding="utf-8")
        hosts.append((sid, round(t0, 2), length))

        for start, d, ln in marks:
            audios.append(f'<audio id="vo{ln}" src="assets/vo/l{ln}.wav" data-start="{start:.3f}" '
                          f'data-duration="{d:.3f}" data-track-index="10" data-volume="1"></audio>')
            chunks = spec["subs"][ln]
            sizes = [len(re.sub("<[^>]+>", "", c)) for c in chunks]
            at = start
            for c, size in zip(chunks, sizes):
                span = d * size / sum(sizes)
                subs.append((at, at + span + (0.2 if c == chunks[-1] else 0), c))
                at += span
        t0 = round(t0 + length, 2)
    total = t0

    for k, (frame, line, frac, name) in enumerate(spec["sfx"]):
        _, marks = scene_lines[frame]
        start, d, _ = marks[line]
        shutil.copy(SFX / f"{name}.wav", p / f"assets/sfx/{name}.wav")
        audios.append(f'<audio id="sfx{k}" src="assets/sfx/{name}.wav" data-start="{start + frac * d:.3f}" '
                      f'data-duration="{dur(SFX / f"{name}.wav"):.3f}" data-track-index="{11 + k % 3}" data-volume="0.4"></audio>')

    cap_html = "".join(f'<div id="cap{i}" class="cap"><span>{c}</span></div>' for i, (_, _, c) in enumerate(subs))
    cap_js = "".join(f'tl.fromTo("#cap{i}",{{opacity:0}},{{opacity:1,duration:.12}},{a:.3f});'
                     f'tl.set("#cap{i}",{{opacity:0}},{b:.3f});' for i, (a, b, _) in enumerate(subs))
    (p / "compositions/captions.html").write_text(
        "<template><style>#cap-root{position:relative;width:1920px;height:1080px}"
        "#cap-root .cap{position:absolute;left:0;width:1920px;top:916px;display:flex;justify-content:center;opacity:0}"
        "#cap-root .cap span{background:rgba(0,0,0,.88);border-radius:4px;padding:12px 28px;"
        "font-family:'Outfit','Inter',sans-serif;font-weight:700;font-size:54px;color:#EDEFF7;white-space:nowrap}"
        "#cap-root .cap b{color:#F2B230}#cap-root .cap b.r{color:#FF4D6D}#cap-root .cap b.n{color:#4ADE9A}</style>"
        f'<div id="cap-root" data-composition-id="captions" data-width="1920" data-height="1080" data-duration="{total}">{cap_html}</div>'
        f"{GSAP}<script>(function(){{const tl=gsap.timeline({{paused:true}});{cap_js}"
        'window.__timelines=window.__timelines||{};window.__timelines["captions"]=tl;})();</script></template>\n',
        encoding="utf-8")

    clip = lambda i, s, d, tr: (f'<div id="h-{i}" {"data-track-kind=\"captions\" " if i == "captions" else ""}data-composition-id="{i}" data-composition-src="compositions/{i}.html" '
                                f'data-start="{s}" data-duration="{d}" data-track-index="{tr}" data-width="1920" '
                                'data-height="1080" style="position:absolute;inset:0"></div>')
    glow = lambda i, x, y, w, h, c: (f'<div id="{i}" style="position:absolute;left:{x}px;top:{y}px;width:{w}px;height:{h}px;'
                                     f'background:radial-gradient(closest-side,{c},transparent)"></div>')
    (p / "index.html").write_text(
        '<!doctype html>\n<html lang="uk"><head><meta charset="UTF-8"><meta name="viewport" content="width=1920, height=1080">\n'
        f"{GSAP}\n<style>*{{margin:0;padding:0;box-sizing:border-box}}html,body{{width:1920px;height:1080px;overflow:hidden;background:#0A0B17}}"
        "#root{position:relative;width:1920px;height:1080px;overflow:hidden;background:#0A0B17}</style></head><body>\n"
        f'<div id="root" data-composition-id="main" data-start="0" data-duration="{total}" data-width="1920" data-height="1080" data-fps="60">\n'
        f'<div id="bg" class="clip" data-start="0" data-duration="{total}" data-track-index="1" data-layout-allow-overflow '
        'style="position:absolute;inset:0;overflow:hidden">'
        + glow("g1", -40, -540, 2000, 1200, "rgba(242,178,48,.12)")
        + glow("g2", 790, 295, 1880, 1400, "rgba(255,77,109,.17)")
        + glow("g3", -810, 250, 2080, 1440, "rgba(79,90,147,.2)") + "</div>\n"
        + "\n".join(clip(i, s, d, 2) for i, s, d in hosts) + "\n" + clip("captions", 0, total, 3) + "\n"
        f'<img id="logo" class="clip" src="assets/logo.svg" data-start="0" data-duration="{total}" data-track-index="4" alt="" '
        'style="position:absolute;right:96px;top:84px;height:48px;opacity:.7">\n'
        + "\n".join(audios) + "\n</div>\n<script>const tl=gsap.timeline({paused:true});\n"
        f'tl.fromTo("#g1",{{x:-30}},{{x:30,duration:{total},ease:"none"}},0);tl.fromTo("#g2",{{y:30}},{{y:-30,duration:{total},ease:"none"}},0);'
        f'tl.fromTo("#g3",{{x:0,y:0}},{{x:50,y:-30,duration:{total},ease:"none"}},0);\n'
        'window.__timelines=window.__timelines||{};window.__timelines["main"]=tl;</script></body></html>\n', encoding="utf-8")
    print(project, "duration", total, "scenes", hosts)


if __name__ == "__main__":
    build("background-06-scope", SCOPE)
    build("background-06-lost-queue", LOST)
