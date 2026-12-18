#!/usr/bin/env python3
"""traces-tools.txt -> public/asm-viz/tools-max.json (лекція 12).

Значення регістрів і прапорців беруться лише з traces-tools.txt (cdb і GDB), тут додаються код і пояснення.
"""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from build import TRACKS, write  # noqa: E402

ROOT = Path(__file__).resolve().parents[2]
SAMPLES = ROOT / "samples/assembler/fundamentals/12-tools"
BITS = {"ZF": 6, "SF": 7, "CF": 0, "OF": 11}

# (початок інструкції, яка виконається наступною; пояснення того, що вже сталося)
STEPS = [
    ("xor rax", "Breakpoint на вході в calc. Масив 3, 9, 4; у {N} — кількість 3. У R8 лежить залишок попереднього коду."),
    ("test", "xor обнулила RAX: для порожнього масиву це готовий результат. ZF = 1."),
    ("jle done", "test перевірила {N}: 3 не нуль і не від’ємне, тому ZF = 0, SF = 0."),
    ("mov rax", "jle не спрацював, виконання йде далі."),
    ("mov r8", "RAX = items[0] = 3. Перший елемент поки що максимум."),
    ("cmp r8", "R8 = 1: індекс елемента, який перевіряється наступним."),
    ("jge done", "cmp обчислила 1 − 3 і виставила прапорці: SF = 1, CF = 1."),
    ("cmp [", "1 < 3, тому jge не спрацював: SF не дорівнює OF."),
    ("jle skip", "cmp порівняла items[1] = 9 з RAX = 3, тобто обчислила 9 − 3."),
    ("mov rax, [{A}+r8", "9 > 3, тому jle не спрацював."),
    ("inc r8", "RAX = 9: знайдено більший елемент."),
    ("jmp next", "R8 = 2."),
    ("cmp r8", "Повернення на мітку next."),
    ("jge done", "cmp обчислила 2 − 3."),
    ("cmp [", "2 < 3: цикл триває."),
    ("jle skip", "cmp порівняла items[2] = 4 з RAX = 9, тобто обчислила 4 − 9."),
    ("inc r8", "4 менше за 9, тому jle перейшов на skip: інструкцію mov пропущено."),
    ("jmp next", "inc збільшила R8 до 3. CF лишився 1 від попереднього cmp: inc його не змінює."),
    ("cmp r8", "Повернення на мітку next."),
    ("jge done", "cmp обчислила 3 − 3: ZF = 1."),
    ("ret", "jge спрацював: SF = OF. Цикл завершено, у RAX — результат 9."),
]


def states(track):
    for line in (ROOT / "tools/asm-viz/traces-tools.txt").read_text(encoding="utf-8").splitlines():
        if line.startswith(track + "|"):
            yield [int(v, 16) for v in line.split("|")[2].split()]


def scene(track):
    name, params = TRACKS[track]
    address, count = params[0], params[1]
    fill = {"A": address, "N": count.upper()}
    code = (SAMPLES / track / "calc.asm").read_text(encoding="utf-8").rstrip().splitlines()
    data = list(states(track))
    assert len(data) == len(STEPS), (track, len(data), len(STEPS))
    steps, previous, flags_before = [], None, None
    for (start, note), (rax, n, r8, efl) in zip(STEPS, data):
        start = start.replace("{A}", address)
        line = next(i for i, t in enumerate(code) if t.strip().startswith(start))
        regs = {"rax": f"{rax:016x}", count: f"{n:016x}", "r8": f"{r8:016x}"}
        flags = {k: (efl >> bit) & 1 for k, bit in BITS.items()}
        step = {
            "line": line,
            "note": note.format(**fill),
            "regs": regs,
            "changed": [k for k in regs if previous and regs[k] != previous[k]],
            "flags": flags,
            "changedFlags": [k for k in flags if flags_before and flags[k] != flags_before[k]],
        }
        previous, flags_before = regs, flags
        steps.append(step)
    roles = {"rax": "максимум", count: "кількість", "r8": "індекс"}
    return {"id": track, "name": name, "code": code, "roles": roles, "steps": steps}


if __name__ == "__main__":
    write("tools-max", "Покрокове виконання calc: пошук максимуму", [scene("masm"), scene("nasm")])
