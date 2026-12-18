#!/usr/bin/env python3
"""traces.txt -> public/asm-viz/*.json для компонента ::asm-viz.

Значення регістрів беруться лише з traces.txt (реальний запуск), тут додаються код, пояснення
та кольори синтаксису (highlight.mjs).
"""
import json
import re
import subprocess
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
SAMPLES = ROOT / "samples/assembler/fundamentals"
TRACKS = {
    "masm": ("MASM (Windows)", ("rcx", "rdx", "r8")),
    "nasm": ("NASM (Linux)", ("rdi", "rsi", "rdx")),
}


def signed(h):
    v = int(h, 16)
    return v - (1 << 64) if v >> 63 else v


def traces(file):
    data = {}
    for line in (ROOT / "tools/asm-viz" / file).read_text().splitlines():
        if line.startswith("#"):
            continue
        track, inputs, values = line.split("|")
        data.setdefault((track, inputs), []).append(values.split())
    return data


def scene(lesson, track, inputs, states):
    name, params = TRACKS[track]
    code = (SAMPLES / lesson / track / "calc.asm").read_text(encoding="utf-8").rstrip().splitlines()
    at = lambda start: next(i for i, t in enumerate(code) if t.strip().startswith(start))
    lines = [at("mov rax"), at("add rax"), at("sub rax"), at("ret")]
    A, B, C = (p.upper() for p in params)
    a, b, c = (int(x) for x in inputs.split())
    r = [signed(s[0]) for s in states]
    notes = [
        f"calc щойно викликана: C++ поклав a = {a} у {A}, b = {b} у {B}, c = {c} у {C}. "
        f"У RAX — залишок попереднього коду. Підсвічена інструкція виконається наступною.",
        f"mov скопіювала {A} у RAX: тепер RAX = a = {r[1]}. Сам {A} не змінився.",
        f"add додала {B} до RAX і записала суму в RAX: {r[1]} + {b} = {r[2]}.",
        f"sub відняла {C} від RAX: {r[2]} − {c} = {r[3]}."
        + (" Від’ємне число записане в доповняльному коді: старші біти заповнені одиницями." if r[3] < 0 else ""),
        f"ret повертає керування в main. C++ бере результат із RAX і друкує {r[3]}.",
    ]
    notes = [re.sub(r"(?<![\w])-(?=\d)", "−", n) for n in notes]
    steps = []
    previous = None
    for i, note in enumerate(notes):
        values = states[min(i, len(states) - 1)]
        regs = dict(zip(("rax", *params), values))
        changed = [k for k in regs if previous and regs[k] != previous[k]]
        previous = regs
        steps.append({"line": lines[i] if i < 4 else -1, "note": note, "regs": regs, "changed": changed})
    roles = {"rax": "результат", params[0]: "a", params[1]: "b", params[2]: "c"}
    return {"id": track, "name": name, "code": code, "roles": roles, "steps": steps}


# біти регістра RFLAGS
FLAGS = {"ZF": 6, "SF": 7, "CF": 0, "OF": 11}

# пояснення до кроків лекції 2: (очікувані прапорці після інструкції, текст)
FLAG_NOTES = {
    "1 2 10": [
        ((1, 0, 0, 0), "calc щойно викликана. Прапорці лишилися від попереднього коду: ZF = 1."),
        ((1, 0, 0, 0), "mov скопіювала a в RAX. Прапорці не змінилися: mov їх не чіпає."),
        ((0, 0, 0, 0), "add: 1 + 2 = 3. Результат не нуль і не від’ємний, перенесення та переповнення немає, тому всі чотири прапорці дорівнюють 0."),
        ((0, 1, 1, 0), "sub: 3 − 10 = −7. SF = 1, бо старший біт результату дорівнює 1. CF = 1: без знака 3 менше за 10, потрібна позика. OF = 0: −7 вміщується в регістр."),
        ((0, 1, 1, 0), "ret повертає керування в main. Прапорці C++ не читає."),
    ],
    "9223372036854775807 1 0": [
        ((1, 0, 0, 0), "calc щойно викликана. a — найбільше число типу long long, b = 1, c = 0."),
        ((1, 0, 0, 0), "mov скопіювала a в RAX. Прапорці не змінилися."),
        ((0, 1, 0, 1), "add: сума дає біти 0x8000000000000000. OF = 1: два додатні числа дали від’ємне. SF = 1. CF = 0: без знака результат вміщується."),
        ((0, 1, 0, 0), "sub відняла 0. SF = 1, бо число досі від’ємне, а OF = 0: саме це віднімання переповнення не дало. Прапорці описують лише останню інструкцію."),
        ((0, 1, 0, 0), "ret повертає керування в main. C++ прочитає RAX як −9223372036854775808."),
    ],
}


def add_flags(sc, states, notes):
    previous = None
    for i, (step, (expected, note)) in enumerate(zip(sc["steps"], notes)):
        value = int(states[min(i, len(states) - 1)][4], 16)
        flags = {name: value >> bit & 1 for name, bit in FLAGS.items()}
        assert tuple(flags.values()) == expected, (sc["id"], i, flags)
        step["flags"] = flags
        step["changedFlags"] = [k for k in flags if previous and flags[k] != previous[k]]
        step["note"] = note
        previous = flags


# vars(): очікувані значення (RAX, RDX) після інструкцій і пояснення; перший крок — вхід у функцію
VARS_NOTES = [
    ((None, None), "calc щойно викликана. У RAX і RDX — те, що лишив попередній код."),
    ((-5, None), "movsx прочитала 1 байт delta (FB) і розширила його знаком: RAX = −5."),
    ((-5, 2026), "movsx прочитала 2 байти year (EA 07): RDX = 2026."),
    ((2021, 2026), "add: −5 + 2026 = 2021."),
    ((2021, 100000), "movsxd прочитала 4 байти visits (A0 86 01 00): RDX = 100000."),
    ((102021, 100000), "add: 2021 + 100000 = 102021."),
    ((5000102021, 100000), "add взяла всі 8 байтів total прямо з пам’яті: RAX = 5000102021. Це значення отримає C++."),
]


def vars_scene(track, states):
    code = (SAMPLES / "02-architecture" / track / "vars.asm").read_text(encoding="utf-8").rstrip().splitlines()
    lines = [i for i, text in enumerate(code) if (text.split() or [""])[0] in ("movsx", "movsxd", "add", "ret")]
    steps, previous = [], None
    for i, (values, (expected, note)) in enumerate(zip(states, VARS_NOTES)):
        regs = dict(zip(("rax", "rdx"), values))
        for value, want in zip(values, expected):
            assert want is None or signed(value) == want, (track, i, regs)
        changed = [k for k in regs if previous and regs[k] != previous[k]]
        previous = regs
        steps.append({"line": lines[i], "note": note, "regs": regs, "changed": changed})
    roles = {"rax": "сума", "rdx": "чергова змінна"}
    return {"id": track, "name": TRACKS[track][0], "code": code, "roles": roles, "steps": steps}


def vars_states():
    data = {}
    for line in (ROOT / "tools/asm-viz/traces-vars.txt").read_text().splitlines():
        if not line.startswith("#"):
            track, values = line.split("|")
            data.setdefault(track, []).append(values.split())
    return data


def write(key, title, scenes):
    doc = {"title": title, "pace": 2200, "scenes": scenes}
    codes = ["\n".join(s["code"]) for s in scenes]
    colored = subprocess.run(["node", str(ROOT / "tools/asm-viz/highlight.mjs")], input=json.dumps(codes),
                             capture_output=True, text=True, check=True).stdout
    for s, tokens in zip(scenes, json.loads(colored)):
        s["tokens"] = tokens
    path = ROOT / "public/asm-viz" / f"{key}.json"
    path.write_text(json.dumps(doc, ensure_ascii=False, indent=1), encoding="utf-8")
    print(path)


def main():
    sets = {
        "intro-calc": ("01-intro", "traces.txt", "5 7 2", "calc(5, 7, 2): регістри крок за кроком"),
        "intro-negative": ("01-intro", "traces.txt", "1 2 10", "calc(1, 2, 10): від’ємний результат"),
        "flags-negative": ("02-architecture", "traces-flags.txt", "1 2 10", "calc(1, 2, 10): регістри та прапорці"),
        "flags-overflow": ("02-architecture", "traces-flags.txt", "9223372036854775807 1 0", "Переповнення та прапорець OF"),
    }
    out = ROOT / "public/asm-viz"
    out.mkdir(parents=True, exist_ok=True)
    for key, (lesson, file, inputs, title) in sets.items():
        data = traces(file)
        scenes = [scene(lesson, t, inputs, data[t, inputs]) for t in TRACKS]
        if lesson == "02-architecture":
            for sc in scenes:
                add_flags(sc, data[sc["id"], inputs], FLAG_NOTES[inputs])
        write(key, title, scenes)
    states = vars_states()
    write("vars-load", "Читання змінних із пам’яті: RAX і RDX", [vars_scene(t, states[t]) for t in TRACKS])


if __name__ == "__main__":
    main()
