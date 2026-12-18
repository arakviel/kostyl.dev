#!/usr/bin/env python3
"""traces-memory.txt -> public/asm-viz/memory-{stack,calls,frame}.json (лекція 5).

Значення регістрів і стека беруться лише з traces-memory.txt (cdb і GDB), тут додаються код,
пояснення та підписи рядків стека.
"""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from build import TRACKS, signed, write  # noqa: E402

ROOT = Path(__file__).resolve().parents[2]
SAMPLES = ROOT / "samples/assembler/fundamentals/05-memory"


def traces(name, track):
    states = []
    for line in (ROOT / "tools/asm-viz/traces-memory.txt").read_text(encoding="utf-8").splitlines():
        if line.startswith("#"):
            continue
        t, n, regs, stack = line.split("|")
        if (t, n) == (track, name):
            states.append((dict(item.split("=") for item in regs.split()), stack.split()))
    return states


def source(name, track):
    code = (SAMPLES / track / f"{name}.asm").read_text(encoding="utf-8").rstrip().splitlines()
    # рядки з інструкціями: з відступом, без коментарів і директив
    skip = (".", ";", "section", "global", "extern", "END", "default")
    instr = [i for i, t in enumerate(code)
             if t.startswith("    ") and t.strip() and not t.strip().startswith(skip)]
    return code, instr


def rows(states, i, label, rbp_base=False):
    """Рядки від вершини стека до адреси повернення в main (RSP на вході у calc)."""
    entry = int(states[0][0]["rsp"], 16)
    regs, stack = states[i]
    rsp = int(regs["rsp"], 16)
    if rsp > entry:
        return []
    previous = {}
    if i:
        p_regs, p_stack = states[i - 1]
        base = int(p_regs["rsp"], 16)
        previous = {base + 8 * k: v for k, v in enumerate(p_stack) if base + 8 * k <= entry}
    result = []
    for k in range((entry - rsp) // 8 + 1):
        address = rsp + 8 * k
        offset = address - entry          # 0, -8, -16 ...
        text = f"RSP+{8 * k}"
        if rbp_base and offset <= -8:
            delta = address - (entry - 8)
            text += " · RBP" + (f"−{-delta}" if delta else "")
        result.append({"address": text, "value": stack[k], "label": label(offset, i, stack[k]),
                       "changed": bool(i) and previous.get(address) != stack[k]})
    return result


def scene(name, track, order, notes, regs_shown, roles, label, rbp_base=False):
    """order — номери інструкцій (серед усіх інструкцій файлу) у порядку виконання."""
    states = traces(name, track)
    code, instr = source(name, track)
    assert len(states) == len(notes), (name, track, len(states), len(notes))
    steps, previous = [], None
    for i, ((values, _), note) in enumerate(zip(states, notes)):
        regs = {r: values[r] for r in regs_shown}
        changed = [r for r in regs if previous and regs[r] != previous[r] and r != "rip"]
        previous = regs
        line = instr[order[i]] if i < len(order) else -1
        steps.append({"line": line, "note": note, "regs": regs, "changed": changed,
                      "stack": rows(states, i, label, rbp_base)})
    return {"id": track, "name": TRACKS[track][0], "code": code, "roles": roles, "steps": steps}


def minus(text):
    return text.replace(" -", " −")


# ---------------------------------------------------------------- push і pop
def stack_scene(track):
    A, B, C = (p.upper() for p in TRACKS[track][1])
    a, b, c = TRACKS[track][1]
    states = traces("stack", track)
    rax = [signed(s[0]["rax"]) for s in states]
    assert rax[4] == 20 and rax[6] == 15 and rax[8] == 22, rax
    notes = [
        f"calc щойно викликана: a = 7 у {A}, b = 5 у {B}, c = 20 у {C}. На вершині стека лежить адреса повернення в main.",
        f"push {A.lower()}: RSP зменшився на 8, і за новою адресою RSP записано 7.",
        f"push {B.lower()}: ще 8 байтів униз, на вершині тепер 5.",
        f"push {C.lower()}: на вершині 20. Під нею 5 і 7: порядок обернений до порядку читання.",
        "pop rax забрав останнє покладене значення: RAX = 20, RSP збільшився на 8.",
        "pop r9: наступним зі стека виходить b = 5.",
        "sub: 20 − 5 = 15.",
        "pop r9: лишилося найдавніше значення, a = 7. RSP повернувся до значення, яке мав на вході.",
        "add: 15 + 7 = 22. На вершині знову адреса повернення, тому ret поверне керування в main.",
    ]
    labels = {0: "адреса повернення в main", -8: "a", -16: "b", -24: "c"}
    roles = {"rax": "результат", a: "a", b: "b", c: "c", "r9": "тимчасовий", "rsp": "вершина стека"}
    return scene("stack", track, list(range(9)), notes, ["rax", a, b, c, "r9", "rsp"], roles,
                 lambda off, i, v: labels[off])


# ---------------------------------------------------------------- call і ret
def calls_scene(track):
    states = traces("calls", track)
    rax = [signed(s[0]["rax"]) for s in states]
    assert rax[3] == 120 and rax[4] == 150 and rax[6] == 9000 and rax[7] == 9015, rax
    in_calc = states[9][0]["rip"]                 # куди повернувся ret з calc
    back_calc = states[8][0]["rip"]               # інструкція після call to_seconds
    back_seconds = states[5][0]["rip"]            # інструкція після call to_minutes
    short = lambda h: "0x" + h.lstrip("0")
    assert states[1][1][0] == back_calc and states[2][1][0] == back_seconds
    assert states[0][1][0] == in_calc
    notes = [
        "calc(2, 30, 15) щойно викликана. На вершині стека — адреса, куди треба повернутися в main.",
        f"call to_seconds поклав у стек {short(back_calc)}, адресу ret у calc, і перейшов до процедури. RIP тепер указує на to_seconds.",
        f"call to_minutes поклав другу адресу, {short(back_seconds)}: це інструкція imul у to_seconds. Адрес повернення в стеку вже три.",
        "imul у to_minutes: 2 × 60 = 120.",
        "add: 120 + 30 = 150 хвилин.",
        f"ret зняв із вершини {short(back_seconds)} у RIP. Виконання продовжується в to_seconds після call.",
        "imul: 150 × 60 = 9000.",
        "add: 9000 + 15 = 9015 секунд.",
        f"ret зняв {short(back_calc)}: керування повернулося в calc, на інструкцію після call to_seconds.",
        "ret із calc зняв останню адресу. Виконується вже код main, який надрукує RAX.",
    ]

    def label(off, i, value):
        if off == 0:
            return "повернення в main"
        return "повернення в calc" if off == -8 else "повернення в to_seconds"

    roles = {"rax": "результат", "rsp": "вершина стека", "rip": "наступна інструкція"}
    return scene("calls", track, [0, 2, 6, 7, 8, 3, 4, 5, 1], notes, ["rax", "rsp", "rip"], roles, label)


# ---------------------------------------------------------------- кадр стека
def frame_scene(track):
    states = traces("frame", track)
    rax = [signed(s[0]["rax"]) for s in states]
    assert rax[5] == 14 and rax[8] == 7 and rax[11] == 98, rax
    A, B, C = (p.upper() for p in TRACKS[track][1])
    notes = [
        f"calc(10, 4, 3): a у {A}, b у {B}, c у {C}. У стеку лише адреса повернення, RBP належить коду, який викликав функцію.",
        "push rbp зберіг старе значення RBP у стеку, щоб повернути його перед ret.",
        "mov rbp, rsp: RBP запам'ятав це місце. До кінця функції він не зміниться.",
        "sub rsp, 16 відвів два місця по 8 байтів. Пам'ять не очищена: там те, що лишилося раніше.",
        "mov rax: скопіювали a.",
        "add: 10 + 4 = 14.",
        "Суму записано в першу локальну змінну, [rbp − 8].",
        "mov rax: знову a.",
        "sub: 10 − 3 = 7.",
        "Різницю записано в другу локальну змінну, [rbp − 16].",
        "mov прочитав sum зі стека: RAX = 14.",
        "imul помножив на diff прямо з пам'яті: 14 × 7 = 98.",
        "mov rsp, rbp звільнив обидві локальні змінні одним рухом: RSP знову вказує на збережений RBP.",
        "pop rbp повернув старе значення RBP. На вершині знову адреса повернення.",
        "ret повернув керування в main. Результат 98 лежить у RAX.",
    ]

    def label(off, i, value):
        if off == 0:
            return "адреса повернення в main"
        if off == -8:
            return "старе значення RBP"
        written = i >= (6 if off == -16 else 9)     # крок, після якого змінну записано
        if not written:
            return "ще не записано: залишок"
        return "sum = a + b" if off == -16 else "diff = a − c"

    roles = {"rax": "результат", "rbp": "опора кадру", "rsp": "вершина стека"}
    return scene("frame", track, list(range(14)), notes, ["rax", "rbp", "rsp"], roles, label, rbp_base=True)


if __name__ == "__main__":
    write("memory-stack", "push і pop: порядок значень у стеку", [stack_scene(t) for t in TRACKS])
    write("memory-calls", "call і ret: адреси повернення у стеку", [calls_scene(t) for t in TRACKS])
    write("memory-frame", "Кадр стека: пролог, локальні змінні, епілог", [frame_scene(t) for t in TRACKS])
