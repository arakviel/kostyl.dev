#!/usr/bin/env python3
"""traces-low-level.txt -> public/asm-viz/low-level-switch.json (лекція 14).

Значення регістрів і стека беруться лише з traces-low-level.txt (cdb і GDB), тут додаються код,
пояснення та підписи рядків стека.
"""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from build import TRACKS, write  # noqa: E402

ROOT = Path(__file__).resolve().parents[2]
SAMPLES = ROOT / "samples/assembler/fundamentals/14-low-level"
FIRST = 7                       # перший показаний стан: перед mov rbx, 0x1111


def traces(track):
    states = []
    for line in (ROOT / "tools/asm-viz/traces-low-level.txt").read_text(encoding="utf-8").splitlines():
        if line.startswith("#"):
            continue
        t, name, regs, stack = line.split("|")
        if t == track:
            states.append((dict(item.split("=") for item in regs.split()), stack.split()))
    return states


def instruction_lines(code, start, end):
    """Номери рядків з інструкціями між двома рядками-межами (не мітки, не директиви, не коментарі)."""
    return [i for i in range(start, end)
            if code[i].startswith("    ") and code[i].strip() and not code[i].strip().startswith((";", "."))
            and not code[i].strip().endswith(":")]


def short(value):
    text = value.lstrip("0")
    return "0x" + (text or "0")


def build_track(track):
    states = traces(track)
    code = (SAMPLES / track / "ctxtrace.asm").read_text(encoding="utf-8").rstrip().splitlines()
    nasm = track == "nasm"
    find = lambda needle, after=0: next(i for i in range(after, len(code)) if code[i].strip().startswith(needle))
    calc_start = find("calc:" if nasm else "calc PROC")
    b_start = find("b_entry:" if nasm else "b_entry PROC")
    sw_start = find("switch_context:" if nasm else "switch_context PROC")
    calc = instruction_lines(code, calc_start, b_start)
    entry = instruction_lines(code, b_start, sw_start)
    switch = instruction_lines(code, sw_start, len(code))
    # порядок виконання: calc (11 інструкцій до call), switch, [перехідник лінкера в MASM], b_entry, switch, решта calc
    walk = calc[:11] + switch + ([None] if not nasm else []) + entry[:4] + switch + calc[11:14]
    last = len(walk) - 1
    pushes = [code[i].split()[1] for i in switch if code[i].split()[0] == "push"]
    pops = [code[i].split()[1] for i in switch if code[i].split()[0] == "pop"]
    first_switch = range(11, 11 + len(switch))
    second_switch = range(len(walk) - 3 - len(switch), len(walk) - 3)

    rsp = lambda k: int(states[k][0]["rsp"], 16)
    word = lambda k, j: states[k][1][j]
    entry_address = word(first_switch.stop - 1, 0)

    def text(i):
        return code[i].split(";")[0].split()

    # підписи рядків стека: оновлюються після кожної інструкції, бо пам'ять стека B використовується двічі
    names, labels_at = {}, {}
    for k in range(1, last + 1):
        e = walk[k - 1]
        if e is not None:
            op = text(e)
            if op[0] == "push":
                who = "RBX із main (push у calc)" if e in calc else f"збережений {op[1]}"
                names[rsp(k)] = who
            elif op[0] == "call":
                names[rsp(k)] = "адреса повернення в calc" if e in calc else "адреса повернення в b_entry"
            elif op[0] == "mov" and op[1] == "rsp," and k - 1 in first_switch:
                for j, reg in enumerate(pops):
                    names[rsp(k) + 8 * j] = f"{reg}: початкове значення 0"
                names[rsp(k) + 8 * len(pops)] = "адреса входу b_entry"
                names[rsp(k) + 8 * len(pops) + 8] = "фальшива адреса повернення"
        labels_at[k] = dict(names)

    def label(k, address, value):
        text_ = labels_at[k].get(address, "")
        if text_ and value in ("0000000000001111", "0000000000002222"):
            text_ += f" = {short(value)}"
        return text_

    def rows(k):
        top = rsp(k)
        before = {rsp(k - 1) + 8 * m: v for m, v in enumerate(states[k - 1][1])} if k else {}
        return [{"address": f"RSP+{8 * j}", "value": value, "label": label(k, top + 8 * j, value),
                 "changed": bool(k) and before.get(top + 8 * j) != value}
                for j, value in enumerate(states[k][1])]

    def note(k):
        e, after, before = walk[k - 1], states[k][0], states[k - 1][0]
        if k == FIRST:
            return ("calc працює на стеку A. Стек B вона вже підготувала: на дні лежить адреса входу в b_entry, під нею "
                    f"{len(pops)} нульових регістрів, а адресу вершини записано в ctx_b. RBX поки містить значення з main.")
        if e is None:
            return ("Перехідник лінкера виконав jmp на b_entry. Він є лише в debug-збірці (інкрементальне зв'язування); "
                    "у release-збірці ret одразу потрапила б у b_entry.")
        op = text(e)
        mnemonic = op[0]
        in_first = (k - 1) in first_switch
        if mnemonic == "mov" and op[1] == "rbx," and op[2] in ("0x1111", "1111h"):
            return "mov записала в RBX число 0x1111: це значення співпрограми A, яке перемикання не має втратити."
        if mnemonic == "lea":
            return "lea підготувала аргументи: адресу, куди зберегти поточний RSP, і адресу, звідки взяти новий."
        if mnemonic == "call" and e in calc:
            return ("call поклала на стек A адресу повернення в calc і перейшла до switch_context. Саме цю адресу зніме "
                    "ret, коли хтось перемкнеться назад на стек A.")
        if mnemonic == "call":
            return ("call поклала на стек B адресу повернення в b_entry. switch_context виконається так само, "
                    "але тепер перемикатиме з B на A.")
        if mnemonic == "push":
            reg = op[1]
            owner = "A" if in_first else "B"
            extra = f" У RBX зараз {short(after['rbx'])}: це значення збережеться разом зі стеком {owner}." if reg == "rbx" else ""
            return f"push {reg}: RSP зменшився на 8, а {reg.upper()} записано на вершину стека {owner}.{extra}"
        if mnemonic == "mov" and op[1] in ("[rdi],", "[rcx],"):
            target = "ctx_a" if in_first else "ctx_b"
            return (f"Поточний RSP записано в {target}: стек заморожено разом зі збереженими регістрами. "
                    "RSP ще вказує на нього.")
        if mnemonic == "mov" and op[1] == "rsp,":
            if in_first:
                return ("RSP узято з ctx_b: вершина стека тепер в іншій ділянці пам'яті. Рядки стека справа показують уже "
                        "стек B, і всі наступні pop та ret працюють із ним.")
            return ("RSP узято з ctx_a: повернулися на стек A. Рядки стека знову показують його: збережені регістри "
                    "та адресу повернення в calc.")
        if mnemonic == "pop":
            reg = op[1]
            value = states[k - 1][1][0]
            extra = ""
            if reg == "rbx" and in_first:
                extra = " RBX став нулем: це початкове значення з підготовленого кадру стека B."
            elif reg == "rbx" and (k - 1) in second_switch:
                extra = " RBX знову 0x1111: значення, яке A зберегла перед перемиканням."
            elif reg == "rbx":
                extra = " RBX повернув значення з main."
            return f"pop {reg}: зі стека знято {short(value)}, RSP збільшився на 8.{extra}"
        if mnemonic == "ret" and in_first:
            return (f"ret зняла зі стека B адресу {short(entry_address)} і перейшла на неї. Виконується b_entry, "
                    "яку ніхто не викликав: керування отримано «поверненням» у підготовлений кадр."
                    if nasm else
                    f"ret зняла зі стека B адресу {short(entry_address)} і перейшла на неї.")
        if mnemonic == "ret" and (k - 1) in second_switch:
            return "ret зняла зі стека A адресу повернення: керування знову в calc, одразу після call switch_context."
        if mnemonic == "mov" and op[1] == "rbx,":
            return "b_entry записала в RBX число 0x2222. Стека A це не стосується: його RBX лежить у збережених регістрах."
        if mnemonic == "mov" and op[1] == "rax,":
            return f"RAX = RBX = {short(after['rbx'])} (4369): значення, яке calc перед перемиканням поклала в RBX, пережило поїздку на інший стек."
        if mnemonic == "pop" or mnemonic == "ret":
            return "ret повертає керування в main."
        return ""

    steps, previous = [], None
    for k in range(FIRST, last + 1):
        regs = {name: states[k][0][name] for name in ("rip", "rsp", "rbx", "rbp")}
        changed = [n for n in regs if previous and regs[n] != previous[n] and n != "rip"]
        previous = regs
        line = walk[k] if walk[k] is not None else -1
        steps.append({"line": line, "note": note(k), "regs": regs, "changed": changed, "stack": rows(k)})
    roles = {"rip": "наступна інструкція", "rsp": "вершина стека", "rbx": "регістр, який треба зберегти",
             "rbp": "базовий регістр кадру"}
    return {"id": track, "name": TRACKS[track][0], "code": code, "roles": roles, "steps": steps}


def main():
    write("low-level-switch", "Перемикання контексту: RSP, RBX і два стеки", [build_track("masm"), build_track("nasm")])


if __name__ == "__main__":
    main()
