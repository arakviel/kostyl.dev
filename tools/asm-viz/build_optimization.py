#!/usr/bin/env python3
"""traces-optimization.txt -> public/asm-viz/optimization-unroll.json (лекція 10).

Значення регістрів і прапорців — лише з реального запуску під дебагером; тут додаються
код, порядок виконаних рядків (перевіряється за RIP) і пояснення.
"""
import re
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from build import TRACKS, write  # noqa: E402

ROOT = Path(__file__).resolve().parents[2]
SAMPLES = ROOT / "samples/assembler/fundamentals/10-optimization"
BITS = {"ZF": 6, "SF": 7, "CF": 0, "OF": 11}
INPUTS = "10 1 2 3 4 5 6 7 8 9 10"


def states(track, name):
    """Список станів: {регістр: 16 hex, "efl": int}. Стан — перед черговою інструкцією."""
    prefix = f"TRACE|{track}|{name}|{INPUTS}|"
    result = []
    for line in (ROOT / "tools/asm-viz/traces-optimization.txt").read_text(encoding="utf-8").splitlines():
        if not line.startswith(prefix):
            continue
        body = line[len(prefix):]
        if body.startswith("eflags"):
            result[-1]["efl"] = int(body.split()[1], 16)
            continue
        for reg, value in re.findall(r"\b(\w+)=([0-9a-f]+)\b", body):
            if reg == "efl":
                result[-1]["efl"] = int(value, 16)
                continue
            if reg == "rip":
                result.append({})
            result[-1][reg] = value
    return result


def scene(track):
    code = (SAMPLES / track / "sum4.asm").read_text(encoding="utf-8").rstrip().splitlines()
    norm = lambda t: " ".join(t.split(";")[0].split())
    at = lambda start: next(i for i, t in enumerate(code) if norm(t).startswith(start))
    masm = track == "masm"
    # вказівник, кінець масиву, кінець четвірок, чотири суми
    ptr, end, end4 = ("rcx", "rdx", "r8") if masm else ("rdi", "rsi", "rdx")
    s0, s1, s2, s3 = ("rax", "r9", "r10", "r11") if masm else ("rax", "r8", "r9", "r10")
    four = at("four:" if masm else ".four:") + 1
    check4 = at("check4:" if masm else ".check4:") + 1
    reduce_ = check4 + 2
    one = at("one:" if masm else ".one:") + 1
    check1 = at("check1:" if masm else ".check1:") + 1

    body4 = [four + i for i in range(5)]
    test4 = [check4, check4 + 1]
    body1 = [one, one + 1]
    test1 = [check1, check1 + 1]
    path = [at("lea"), at(f"mov {end4}"), at(f"sub {end4}"), at(f"and {end4}"), at(f"add {end4}"),
            at("xor eax"), at(f"xor {s1}d"), at(f"xor {s2}d"), at(f"xor {s3}d"), at("jmp")]
    path += test4 + body4 + test4 + body4 + test4
    path += [reduce_, reduce_ + 1, reduce_ + 2, reduce_ + 3]
    path += test1 + body1 + test1 + body1 + test1
    path += [check1 + 2]

    trace = states(track, "sum4")[:len(path)]
    assert len(trace) == len(path), (track, len(trace), len(path))
    seen = {}
    for line, state in zip(path, trace):
        assert seen.setdefault(line, state["rip"]) == state["rip"], (track, line, state["rip"])
    assert len(set(seen.values())) == len(seen)
    assert int(trace[-1]["rax"], 16) == 55, trace[-1]["rax"]

    P, E, E4 = ptr.upper(), end.upper(), end4.upper()
    A, B, C, D = (r.upper() for r in (s0, s1, s2, s3))
    notes = [
        f"Масив 1, 2, …, 10: його адреса в {P}, кількість 10 — у {E}. Підсвічена інструкція виконається наступною.",
        f"lea порахувала адресу кінця масиву: початок + 10·8 байтів. Далі {E} означає «кінець».",
        f"У {E4} скопійовано кінець масиву.",
        f"{E4} − {P} = 0x50, тобто 80 байтів: розмір масиву.",
        "and з −32 обнулила п’ять молодших бітів: 80 → 64. Це 8 елементів, дві повні четвірки.",
        f"{E4} = початок + 64: тут закінчуються четвірки.",
        f"{A} = 0: перша з чотирьох сум.",
        f"{B} = 0: друга сума.",
        f"{C} = 0: третя сума.",
        f"{D} = 0: четверта сума. Далі — перехід на перевірку.",
        f"Перевірка перед тілом: чи дійшов {P} до {E4}?",
        "CF = 1: вказівник менший за межу, тому jb перейде в тіло.",
        "Тіло: чотири додавання в чотири різні регістри. Жодне не чекає на інше.",
        f"{A} = 1. Наступне додавання пише в {B} і від {A} не залежить.",
        f"{B} = 2.",
        f"{C} = 3.",
        f"{D} = 4. Вказівник пересувається одразу на 32 байти — чотири елементи.",
        f"{P} збільшився на 0x20.",
        "CF = 1: лишилася друга четвірка.",
        f"Друга ітерація: до {A} = 1 зараз додасться 5.",
        f"{A} = 6.",
        f"{B} = 2 + 6 = 8.",
        f"{C} = 3 + 7 = 10.",
        f"{D} = 4 + 8 = 12.",
        f"{P} = початок + 64 = {E4}.",
        "ZF = 1, CF = 0: вказівник дорівнює межі, jb не переходить. Було лише 2 переходи назад замість 8.",
        f"Четвірки закінчилися. Залишилося скласти суми: {A} + {B}.",
        f"{A} = 6 + 8 = 14. Далі {C} + {D}.",
        f"{C} = 10 + 12 = 22.",
        f"{A} = 14 + 22 = 36 — сума перших восьми елементів. Далі — залишок.",
        f"Перевірка залишку: чи дійшов {P} до {E}?",
        "CF = 1: є ще елементи.",
        "Залишок додається по одному, вже в один регістр.",
        f"{A} = 36 + 9 = 45.",
        f"{P} пересунуто на 8 байтів.",
        "CF = 1: лишився останній елемент.",
        f"Залишилося додати до 45 останній елемент, 10.",
        f"{A} = 55.",
        f"{P} = {E}: кінець масиву.",
        "ZF = 1: залишок закінчився, переходу немає.",
        "ret повертає 55 у RAX.",
    ]
    assert len(notes) == len(path), (len(notes), len(path))
    roles = {s0: "сума 0", s1: "сума 1", s2: "сума 2", s3: "сума 3", ptr: "вказівник",
             end4: "кінець четвірок", end: "кінець масиву"}
    steps, previous = [], None
    for line, state, note in zip(path, trace, notes):
        regs = {r: state[r] for r in roles}
        step = {"line": line, "note": note, "regs": regs,
                "changed": [r for r in regs if previous and regs[r] != previous["regs"][r]],
                "flags": {k: state["efl"] >> b & 1 for k, b in BITS.items()}}
        step["changedFlags"] = [k for k, v in step["flags"].items() if previous and previous["flags"][k] != v]
        previous = step
        steps.append(step)
    return {"id": track, "name": TRACKS[track][0], "code": code, "roles": roles, "steps": steps}


write("optimization-unroll", "Розгорнутий цикл із чотирма сумами", [scene(t) for t in TRACKS])
