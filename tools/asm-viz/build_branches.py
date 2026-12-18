#!/usr/bin/env python3
"""traces-branches.txt -> public/asm-viz/branches-*.json (лекція 7).

Значення регістрів і прапорців — лише з реального запуску під дебагером; тут додаються
код, порядок виконаних рядків (перевіряється за RIP) і пояснення.
"""
import re
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from build import TRACKS, write  # noqa: E402

ROOT = Path(__file__).resolve().parents[2]
SAMPLES = ROOT / "samples/assembler/fundamentals/07-branches"
BITS = {"ZF": 6, "SF": 7, "CF": 0, "OF": 11}


def states(track, name, inputs):
    """Список станів: {регістр: 16 hex, "efl": int}. Стан — перед черговою інструкцією."""
    prefix = f"TRACE|{track}|{name}|{inputs}|"
    result = []
    for line in (ROOT / "tools/asm-viz/traces-branches.txt").read_text(encoding="utf-8").splitlines():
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


def code_of(track, name):
    return (SAMPLES / track / f"{name}.asm").read_text(encoding="utf-8").rstrip().splitlines()


def find(code, start):
    """Номер рядка, інструкція якого починається з start."""
    norm = lambda t: " ".join(t.split(";")[0].split())
    return next(i for i, t in enumerate(code) if norm(t).startswith(start))


def check_rip(path, trace):
    """Один рядок коду — одна адреса: порядок рядків збігається з тим, що зробив процесор."""
    seen = {}
    for line, state in zip(path, trace):
        assert seen.setdefault(line, state["rip"]) == state["rip"], (line, state["rip"])
    assert len(set(seen.values())) == len(seen)


def scene(track, code, roles, path, trace, notes, flags=False):
    steps = []
    previous = None
    for line, state, note in zip(path, trace, notes):
        regs = {r: state[r] for r in roles}
        step = {"line": line, "note": note, "regs": regs,
                "changed": [r for r in regs if previous and regs[r] != previous["regs"][r]]}
        if flags:
            step["flags"] = {k: state["efl"] >> b & 1 for k, b in BITS.items()}
            step["changedFlags"] = [k for k, v in step["flags"].items() if previous and previous["flags"][k] != v]
        previous = step
        steps.append(step)
    return {"id": track, "name": TRACKS[track][0], "code": code, "roles": roles, "steps": steps}


def loop_scene(track):
    code = code_of(track, "squares")
    count = "rdx" if track == "masm" else "rsi"
    body = [find(code, s) for s in ("cmp r8", "jge", "mov r9", "imul r9", "add rax", "inc r8", "jmp")]
    path = [find(code, "mov rax"), find(code, "mov r8")] + body * 3 + body[:2] + [find(code, "ret")]
    trace = states(track, "squares", "3 2 -3 4")[:len(path)]
    check_rip(path, trace)
    items, squares, sums = [2, -3, 4], [4, 9, 16], [4, 13, 29]
    num = lambda v: str(v).replace("-", "−")
    notes = [
        f"calc щойно викликана. Масив {{2, −3, 4}}: його адреса в параметрі, кількість 3 — у {count.upper()}. "
        "Підсвічена інструкція виконається наступною.",
        "RAX обнулено: тут накопичується сума.",
    ]
    for i in range(3):
        notes += [
            f"Ітерація i = {i}. Перевірка умови: cmp віднімає 3 від R8 і лише виставляє прапорці.",
            f"cmp виконано: {i} − 3 < 0, тому SF = 1, а OF = 0. jge переходить, коли SF = OF, отже перехід не відбудеться.",
            f"Тіло циклу: читаємо items[{i}] за адресою база + {i}·8.",
            f"У R9 лежить {num(items[i])}. imul піднесе його до квадрата.",
            f"R9 = {squares[i]}. Додаємо до суми.",
            f"RAX = {sums[i]}. Далі збільшуємо номер.",
            f"R8 = {i + 1}. jmp повертає виконання на перевірку умови.",
        ]
    notes += [
        "i = 3. Перевірка виконується вчетверте: саме вона зупиняє цикл.",
        "3 − 3 = 0: ZF = 1, SF = OF = 0. Умова jge справджується, цикл завершено.",
        "ret повертає керування в main. Результат 29 лежить у RAX.",
    ]
    roles = {"rax": "сума", "r8": "номер i", "r9": "елемент і його квадрат"}
    return scene(track, code, roles, path, trace, notes, flags=True)


def switch_scene(track):
    code = code_of(track, "calculator")
    op, x, y = ("rcx", "rdx", "r8") if track == "masm" else ("rdi", "rsi", "rdx")
    path = [find(code, s) for s in ("cmp", "ja", "lea rax, " + ("table" if track == "masm" else "[table]"), "jmp")]
    start = find(code, "op_mul:" if track == "masm" else ".op_mul:")
    path += [start + 1, start + 2, start + 3]
    trace = states(track, "calculator", "2 20 3")[:len(path)]
    check_rip(path, trace)
    O = op.upper()
    notes = [
        f"calc(2, 20, 3): код операції op = 2 у {O}. Спершу перевірка, чи є така гілка в таблиці.",
        "cmp порівняла 2 з 4. ja переходить, коли op більше 4 без знака. 2 менше, перехід не відбувається.",
        "lea кладе в RAX адресу початку таблиці переходів.",
        f"У RAX — адреса таблиці. jmp читає 8 байтів за адресою таблиця + {O}·8, тобто третій запис, і переходить за прочитаною адресою.",
        "Одним переходом процесор опинився в гілці множення. Жодна інша гілка не перевірялася.",
        "RAX = 20. imul множить його на y.",
        "RAX = 60. ret повертає результат.",
    ]
    roles = {"rax": "результат / адреса таблиці", op: "op", x: "x", y: "y"}
    return scene(track, code, roles, path, trace, notes, flags=True)


def rep_scene(track):
    code = code_of(track, "fill")
    if track == "masm":
        before = [find(code, s) for s in ("mov r10", "mov rdi, rcx", "mov rax", "mov rcx", "cld")]
        after = find(code, "mov rdi, r10")
    else:
        before = [find(code, s) for s in ("mov rax", "mov rcx", "cld")]
        after = find(code, "ret")
    path = before + [find(code, "rep stosq")] * 4 + [after]
    trace = states(track, "fill", "4 7")[:len(path)]
    check_rip(path, trace)
    start = "calc(items, 4, 7): треба записати 7 у чотири елементи по 8 байтів."
    if track == "masm":
        notes = [
            start + " У Windows RDI належить тому, хто викликав, тому спершу його значення копіюється в R10.",
            "Старе значення RDI збережене. Тепер RDI має вказувати на масив.",
            "У RDI — адреса першого елемента. У RAX кладемо значення, яке треба записати.",
            "RAX = 7. У RCX — кількість повторень.",
            "RCX = 4. cld скидає прапорець напрямку: адреси зростатимуть.",
        ]
    else:
        notes = [
            start + " Адреса масиву вже в RDI, лишилися значення та кількість.",
            "RAX = 7. У RCX — кількість повторень.",
            "RCX = 4. cld скидає прапорець напрямку: адреси зростатимуть.",
        ]
    notes += [
        "rep stosq почне виконуватися. Кожен крок дебагера — одне повторення тієї самої інструкції.",
        "Записано перший елемент: RDI зріс на 8, RCX зменшився на 1. Адреса наступної інструкції не змінилася.",
        "Записано другий елемент. RCX = 2.",
        "Записано третій елемент. RCX = 1.",
        "RCX = 0: повторення закінчилися, процесор перейшов далі. RDI вказує на перший байт за масивом (початок + 32)."
        + (" Залишилося повернути RDI з R10." if track == "masm" else ""),
    ]
    roles = {"rax": "значення", "rcx": "лічильник", "rdi": "куди писати"}
    return scene(track, code, roles, path, trace, notes)


write("branches-loop", "Цикл по масиву: сума квадратів", [loop_scene(t) for t in TRACKS])
write("branches-switch", "Таблиця переходів: calc(2, 20, 3)", [switch_scene(t) for t in TRACKS])
write("branches-rep", "rep stosq: заповнення масиву", [rep_scene(t) for t in TRACKS])
