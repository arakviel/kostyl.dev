#!/usr/bin/env python3
"""traces-c-interop.txt -> public/asm-viz/c-interop-{digits,print}.json (лекція 13).

Значення регістрів і стека беруться лише з traces-c-interop.txt (cdb і GDB); тут додаються код,
пояснення та підписи рядків стека.
"""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from build import write  # noqa: E402

ROOT = Path(__file__).resolve().parents[2]
SAMPLES = ROOT / "samples/assembler/fundamentals/13-c-interop"
NAMES = {"masm": "MASM (Windows)", "nasm": "NASM (Linux)"}


def traces(name, track):
    states = []
    for line in (ROOT / "tools/asm-viz/traces-c-interop.txt").read_text(encoding="utf-8").splitlines():
        if line.startswith("#"):
            continue
        t, n, regs, stack = line.split("|")
        if (t, n) == (track, name):
            states.append((dict(item.split("=") for item in regs.split()), stack.split()))
    return states


def source(name, track):
    code = (SAMPLES / track / f"{name}.asm").read_text(encoding="utf-8").rstrip().splitlines()
    instr = [i for i, t in enumerate(code) if t.startswith("    ") and t.strip() and not t.strip().startswith(";")]
    return code, instr


def num(h):
    return int(h, 16)


def rows(states, i, label, limit=None):
    """Рядки стека від RSP до адреси повернення; label(відстань_від_входу) -> підпис."""
    entry = num(states[0][0]["rsp"])
    regs, stack = states[i]
    rsp = num(regs["rsp"])
    count = (entry - rsp) // 8 + 1
    previous = {}
    if i:
        p_regs, p_stack = states[i - 1]
        base = num(p_regs["rsp"])
        previous = {base + 8 * k: v for k, v in enumerate(p_stack)}
    result = []
    for k in range(limit or count):
        address = rsp + 8 * k
        result.append({"address": f"RSP+{8 * k}", "value": stack[k], "label": label(address - entry),
                       "changed": bool(i) and previous.get(address) != stack[k]})
    return result


def scene(name, track, notes, shown, roles, label, limit=None):
    states = traces(name, track)
    code, instr = source(name, track)
    assert len(states) == len(notes) == len(instr[: len(notes)]), (name, track, len(states), len(notes))
    steps, previous = [], None
    for i, ((values, _), note) in enumerate(zip(states, notes)):
        regs = {r: values[r] for r in shown}
        changed = [r for r in regs if previous and regs[r] != previous[r]]
        previous = regs
        steps.append({"line": instr[i], "note": note, "regs": regs, "changed": changed,
                      "stack": rows(states, i, label, limit)})
    return {"id": track, "name": NAMES[track], "code": code, "roles": roles, "steps": steps}


def digits_scene(track):
    states = traces("digits", track)
    rax = [num(s[0]["rax"]) for s in states]
    assert rax[1:] == [1, 10, 12, 120, 123, 1230, 1234, 12340, 12345, 123450, 123456, 1234560, 1234567,
                       12345670, 12345678][:15], rax
    if track == "masm":
        params = ["RCX", "RDX", "R8", "R9"]
        stack_at = ["[rsp+40]", "[rsp+48]", "[rsp+56]", "[rsp+64]"]
        where = params + [f"стека, {a}" for a in stack_at]
        labels = {0: "адреса повернення", 8: "тіньовий простір (RCX)", 16: "тіньовий простір (RDX)",
                  24: "тіньовий простір (R8)", 32: "тіньовий простір (R9)", 40: "a5", 48: "a6", 56: "a7", 64: "a8"}
        limit = 9
    else:
        params = ["RDI", "RSI", "RDX", "RCX", "R8", "R9"]
        stack_at = ["[rsp+8]", "[rsp+16]"]
        where = params + [f"стека, {a}" for a in stack_at]
        labels = {0: "адреса повернення", 8: "a7", 16: "a8"}
        limit = 3
    notes = [f"calc щойно викликана. Параметри a1...a4 лежать у регістрах, a5...a8 у пам'яті. "
             f"Підсвічена інструкція виконається наступною."
             if track == "masm" else
             "calc щойно викликана. Параметри a1...a6 лежать у регістрах, a7 і a8 у пам'яті. "
             "Підсвічена інструкція виконається наступною."]
    for k in range(8):
        if k == 0:
            notes.append(f"mov скопіювала a1 з {where[0]} у RAX: RAX = 1.")
            continue
        notes.append(f"imul помножила RAX на 10: RAX = {rax[2 * k]}.")
        from_where = where[k]
        notes.append(f"add додала a{k + 1} із {from_where}: RAX = {rax[2 * k + 1]}."
                     + (" Цей параметр лежить у стеку, і читання не змінює його." if k >= len(params) else ""))
    notes = notes[:16]
    assert len(notes) == 16
    roles = {"rax": "результат", "rsp": "вершина стека"}
    return scene("digits", track, notes, ["rax", "rsp"], roles, lambda off: labels[off], limit)


def print_scene(track):
    states = traces("print", track)
    r = lambda i, k: num(states[i][0][k])
    short = lambda h: "0x" + h.lstrip("0")
    if track == "masm":
        assert (r(0, "rcx"), r(0, "rdx"), r(0, "r8")) == (5, 7, 2)
        assert (r(2, "rax"), r(3, "rax"), r(4, "rax")) == (5, 0xC, 0xA) and r(10, "rcx") != 5
        notes = [
            "calc щойно викликана: a = 5 у RCX, b = 7 у RDX, c = 2 у R8. Для printf їх треба посунути на одне місце праворуч.",
            "sub rsp, 56 відвела 56 байтів: 32 тіньового простору, 8 під п'ятий аргумент, 8 під результат, 8 для вирівнювання.",
            "mov: RAX = a = 5.",
            "add: RAX = a + b = 12 (0xC).",
            "sub: RAX = a + b − c = 10 (0xA). Це результат функції.",
            "mov [rsp+40], rax зберегла результат у стек: printf змінить RAX, а після виклику він знадобиться.",
            "mov [rsp+32], rax поклала п'ятий аргумент туди, де printf шукатиме його: одразу над тіньовим простором.",
            "mov r9, r8: c стає четвертим аргументом. Спершу R9, бо R8 заповниться наступним.",
            "mov r8, rdx: b стає третім аргументом. Старе R8 уже скопійоване, тож нічого не втрачено.",
            "mov rdx, rcx: a стає другим аргументом. Тепер значення з RCX скопійоване.",
            "lea rcx, [fmt] записала в RCX адресу рядка формату: це перший аргумент. Усе готове до call printf.",
        ]
        labels = {0: "адреса повернення в main", -8: "вирівнювання", -16: "результат (зберегли)",
                  -24: "5-й аргумент printf", -32: "тіньовий простір", -40: "тіньовий простір",
                  -48: "тіньовий простір", -56: "тіньовий простір"}
        shown = ["rax", "rcx", "rdx", "r8", "r9", "rsp"]
        roles = {"rax": "результат", "rcx": "1-й аргумент", "rdx": "2-й", "r8": "3-й", "r9": "4-й", "rsp": "вершина стека"}
    else:
        assert (r(0, "rdi"), r(0, "rsi"), r(0, "rdx")) == (5, 7, 2)
        assert r(3, "rbx") == 0xC and r(4, "rbx") == 0xA and r(10, "rax") == 0
        notes = [
            "calc щойно викликана: a = 5 у RDI, b = 7 у RSI, c = 2 у RDX. Для printf їх треба посунути на одне місце праворуч.",
            "push rbx зберегла старий RBX у стеку. Заодно RSP став кратним 16: до виклику не треба нічого віднімати.",
            "mov rbx, rdi: RBX = a = 5. RBX переживе виклик printf.",
            "add: RBX = a + b = 12 (0xC).",
            "sub: RBX = a + b − c = 10 (0xA). Це результат функції.",
            "mov r8, rbx: результат стає п'ятим аргументом.",
            "mov rcx, rdx: c стає четвертим аргументом. Значення в RCX було зайве.",
            "mov rdx, rsi: b стає третім аргументом. Копія c уже в RCX.",
            "mov rsi, rdi: a стає другим аргументом.",
            "lea rdi, [fmt] записала в RDI адресу рядка формату: це перший аргумент.",
            "xor eax, eax обнулила AL: жоден аргумент не йде в регістрах XMM. Усе готове до call printf.",
        ]
        labels = {0: "адреса повернення в main", -8: "збережений RBX"}
        shown = ["rax", "rdi", "rsi", "rdx", "rcx", "r8", "rbx", "rsp"]
        roles = {"rax": "AL = кількість XMM", "rdi": "1-й аргумент", "rsi": "2-й", "rdx": "3-й", "rcx": "4-й",
                 "r8": "5-й", "rbx": "результат", "rsp": "вершина стека"}
    return scene("print", track, notes, shown, roles, lambda off: labels[off])


def main():
    write("c-interop-digits", "Вісім параметрів: регістри та стек", [digits_scene(t) for t in NAMES])
    write("c-interop-print", "Підготовка аргументів для printf", [print_scene(t) for t in NAMES])


if __name__ == "__main__":
    main()
