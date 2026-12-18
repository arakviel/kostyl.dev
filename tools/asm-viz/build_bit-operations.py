#!/usr/bin/env python3
"""traces-bit-operations.txt -> public/asm-viz/bit-operations-*.json (лекція 6).

Значення регістрів і прапорців беруться лише з трасування (реальний запуск), тут додаються код і пояснення.
"""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from build import TRACKS, write  # noqa: E402

ROOT = Path(__file__).resolve().parents[2]
SAMPLES = ROOT / "samples/assembler/fundamentals/06-bit-operations"
BITS = {"CF": 0, "ZF": 6, "SF": 7, "OF": 11}


def traces():
    data = {}
    for line in (ROOT / "tools/asm-viz/traces-bit-operations.txt").read_text(encoding="utf-8").splitlines():
        if not line.startswith("#"):
            track, name, _, values = line.split("|")
            data.setdefault((track, name), []).append(dict(v.split("=") for v in values.split()))
    return data


def code_of(track, name):
    return (SAMPLES / track / f"{name}.asm").read_text(encoding="utf-8").rstrip().splitlines()


def find(code, start, after=0):
    return next(i for i, text in enumerate(code) if i >= after and " ".join(text.split()).startswith(start))


def scene(track, name, states, lines, notes, regs, roles, flag_names, bits=None):
    code = code_of(track, name)
    assert len(states) == len(lines) == len(notes), (track, name, len(states), len(lines), len(notes))
    steps, prev_regs, prev_flags = [], None, None
    for state, line, note in zip(states, lines, notes):
        values = {r: state[r] for r in regs}
        flags = {f: int(state["efl"], 16) >> BITS[f] & 1 for f in flag_names}
        steps.append({
            "line": line, "note": note, "regs": values,
            "changed": [r for r in regs if prev_regs and values[r] != prev_regs[r]],
            "flags": flags,
            "changedFlags": [f for f in flags if prev_flags and flags[f] != prev_flags[f]],
        })
        prev_regs, prev_flags = values, flags
    result = {"id": track, "name": TRACKS[track][0], "code": code, "roles": roles, "steps": steps}
    if bits:
        result["bits"] = bits
    return result


def loop_scene(track, states):
    code = code_of(track, "mulrep")
    mov0, mov1 = find(code, "mov rax, 0"), find(code, "mov r9")
    test, jz = find(code, "test r9"), find(code, "jz")
    add, dec, jnz, ret = find(code, "add rax"), find(code, "dec r9"), find(code, "jnz"), find(code, "ret")
    a = TRACKS[track][1][0].upper()
    lines = [mov0, mov1, test, jz, add, dec, jnz, add, dec, jnz, add, dec, jnz, ret]
    notes = [
        f"calc(5, 3): у {a} лежить a = 5, лічильником буде b = 3. Підсвічена інструкція виконається наступною.",
        "mov обнулила накопичену суму. Прапорці не змінилися.",
        "mov поклала b у лічильник R9.",
        "test r9, r9 лише встановила прапорці: R9 = 3, тому ZF = 0.",
        "jz не переходить, бо ZF = 0. Починається перший повтор.",
        "add: сума стала 5.",
        "dec: лишилося 2 повтори. ZF = 0, тому jnz повернеться до мітки.",
        "jnz перейшла назад. Другий повтор: ще раз add.",
        "add: сума стала 10.",
        "dec: лишився 1 повтор, ZF = 0.",
        "jnz перейшла назад. Третій повтор.",
        "add: сума стала 15.",
        "dec: лічильник дійшов до нуля, ZF = 1.",
        "jnz не переходить, бо ZF = 1. Далі ret, функція повертає 15.",
    ]
    return scene(track, "mulrep", states, lines, notes, ("rax", "r9"),
                 {"rax": "сума", "r9": "лічильник"}, ("ZF",))


def adc_scene(track, states):
    code = code_of(track, "wide")
    start = find(code, "calc")
    end = find(code, "ret", start)
    lines = list(range(start + 1, end + 1))
    notes = [
        "a = 0:FFFFFFFFFFFFFFFF, b = 0:1 (старша половина : молодша). У RAX — залишок попереднього коду.",
        "Молодша половина a прочитана з пам’яті в RAX.",
        "add: FFFF FFFF FFFF FFFF + 1 = 0 і перенесення. CF = 1 і ZF = 1: у 64 бітах лишився нуль.",
        "mov записала молодшу половину суми в пам’ять. Прапорці не змінилися.",
        "mov прочитала старшу половину a, тобто 0. CF досі 1.",
        "adc: 0 + 0 + CF = 1. Перенесення з молодшої половини потрапило в старшу. Нове перенесення CF = 0.",
        "mov записала старшу половину. Сума — 0000000000000001:0000000000000000, тобто 2^64.",
    ]
    return scene(track, "wide", states, lines, notes, ("rax",), {"rax": "чергова половина"},
                 ("CF", "ZF", "SF", "OF"))


def shift_scene(track, states):
    code = code_of(track, "shifts")
    lines = [find(code, s) for s in ("mov rax", "sar al", "shr al", "shl al", "rol al", "ror al", "ret")]
    notes = [
        "calc(181): підсвічена інструкція покладе a в RAX. У колонці бітів — молодший байт, регістр AL.",
        "AL = 1011 0101 (B5): 181 без знака або −75 зі знаком.",
        "sar al, 1: біти зсунулися праворуч, зліва повторився знаковий біт 1. Правий біт (1) пішов у CF. "
        "Вийшло DA, зі знаком −38.",
        "shr al, 1: зліва зайшов 0, правий біт (0) пішов у CF. Вийшло 6D = 109.",
        "shl al, 2: два біти вийшли ліворуч, праворуч зайшли два нулі. CF = останній з тих, що вийшли, тобто 1.",
        "rol al, 4: тетради помінялися місцями, B4 стало 4B. Жоден біт не загубився, CF = молодший біт результату.",
        "ror al, 1: правий біт 1 повернувся зліва. CF = копія нового старшого біта. Результат A5 = 165.",
    ]
    return scene(track, "shifts", states, lines, notes, ("rax",), {"rax": "a"}, ("CF",), bits=8)


def main():
    data = traces()
    for key, name, title, build in (
        ("bit-operations-loop", "mulrep", "Цикл із лічильником: 5 · 3 повторним додаванням", loop_scene),
        ("bit-operations-adc", "wide", "128-бітне додавання: add і adc", adc_scene),
        ("bit-operations-shifts", "shifts", "Зсуви та обертання байта", shift_scene),
    ):
        write(key, title, [build(t, data[t, name]) for t in TRACKS])


if __name__ == "__main__":
    main()
