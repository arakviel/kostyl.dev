#!/usr/bin/env python3
"""traces-interrupts.txt -> public/asm-viz/interrupts-{syscall,iret,avr}.json (лекція 8).

Значення регістрів і стека беруться лише з traces-interrupts.txt (GDB на x86-64, GDB з QEMU,
avr-gdb із simavr), тут додаються код і пояснення.
"""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from build import write  # noqa: E402

ROOT = Path(__file__).resolve().parents[2]
SAMPLES = ROOT / "samples/assembler/fundamentals/08-interrupts"


def traces(name):
    states = []
    for line in (ROOT / "tools/asm-viz/traces-interrupts.txt").read_text(encoding="utf-8").splitlines():
        if line.startswith(f"{name}|"):
            parts = line.split("|")
            values = dict(item.split("=") for item in parts[1].split() if "=" in item)
            # у трейсі AVR байти стека записані одним полем після stack=
            if "stack=" in parts[1]:
                stack = parts[1].split("stack=")[1].split()
            else:
                stack = parts[2].split() if len(parts) > 2 else []
            states.append((values, stack))
    return states


def source(path):
    code = (SAMPLES / path).read_text(encoding="utf-8").rstrip().splitlines()

    def find(start, after=0):
        return next(i for i in range(after, len(code)) if code[i].strip().startswith(start))

    return code, find


def build(states, code, notes, lines, names, roles, stack_rows, flags=None, bits=None):
    assert len(states) == len(notes) == len(lines), (len(states), len(notes), len(lines))
    steps, previous, previous_flags, previous_stack = [], None, None, {}
    for i, ((values, stack), note) in enumerate(zip(states, notes)):
        regs = {shown: values[key].rjust(width, "0") for shown, (key, width) in names.items()}
        changed = [r for r in regs if previous and regs[r] != previous[r] and r not in ("ip", "rip", "pc")]
        previous = regs
        rows = stack_rows(values, stack)
        for row in rows:
            row["changed"] = bool(i) and previous_stack.get(row["address"]) != row["value"]
        previous_stack = {row["address"]: row["value"] for row in rows}
        step = {"line": lines[i], "note": note, "regs": regs, "changed": changed}
        if stack_rows is not no_stack:
            step["stack"] = rows
        if flags:
            current = flags(values)
            step["flags"] = current
            step["changedFlags"] = [k for k in current if previous_flags and current[k] != previous_flags[k]]
            previous_flags = current
        steps.append(step)
    scene = {"id": "nasm", "code": code, "roles": roles, "steps": steps}
    if bits:
        scene["bits"] = bits
    return scene


def no_stack(values, stack):
    return []


def syscall_scene():
    states = traces("syscall")
    code, find = source("nasm/hello.asm")
    lines = [find("mov eax"), find("mov edi"), find("lea rsi"), find("mov edx"), find("syscall"), find("ret")]
    notes = [
        "calc щойно викликана. У регістрах — параметри C++ та залишки попереднього коду. Підсвічена інструкція виконається наступною.",
        "mov записала номер виклику в RAX: 1 означає write.",
        "Перший аргумент, дескриптор 1 (stdout), записано в RDI. Значення a, яке там було, втрачене.",
        "lea записала в RSI адресу рядка.",
        "У RDX — кількість байтів: 0x0F = 15. Усе готове для ядра.",
        "syscall виконалася: ядро надрукувало рядок і повернуло 15 у RAX. RCX тепер містить адресу наступної інструкції, "
        "R11 — прапорці (0x346: це 0x246 і прапорець TF, який дебагер увімкнув для одного кроку). Старі значення RCX та R11 зникли.",
    ]
    names = {r: (r, 16) for r in ("rax", "rdi", "rsi", "rdx", "rcx", "r11", "rip")}
    roles = {"rax": "номер виклику, потім результат", "rdi": "аргумент 1: дескриптор", "rsi": "аргумент 2: адреса",
             "rdx": "аргумент 3: довжина", "rcx": "після syscall: куди повернутися",
             "r11": "після syscall: старі прапорці", "rip": "адреса наступної інструкції"}
    scene = build(states, code, notes, lines, names, roles, no_stack)
    scene["name"] = "NASM (Linux x86-64)"
    return scene


def iret_scene():
    states = traces("iret")
    code, find = source("boot/iret.asm")
    handler = find("handler:")
    order = [find("mov ax, 1"), find("mov cx, 7"), find("xor bx"), find("int 0x40"), find("push cx", handler),
             find("mov cx, 41", handler), find("add ax", handler), find("pop cx", handler), find("iret", handler),
             find("mov bx, ax"), find("cli", find("mov bx, ax"))]
    notes = [
        "Таблиця векторів уже заповнена, переривання дозволені: IF = 1. SP = 0x7C00, стек порожній.",
        "AX = 1. Це значення обробник змінить.",
        "CX = 7. Обробник скористається CX і мусить повернути сімку.",
        "xor bx, bx дала нуль, тому ZF = 1. Далі — int 0x40.",
        "int 0x40: процесор поклав у стек FLAGS (0246), CS (0000) та IP (7C1F), скинув IF і взяв із таблиці адресу обробника. "
        "SP зменшився на 6.",
        "Обробник зберіг CX у стеку: ще 2 байти.",
        "CX = 41 (0x29). Регістр перерваної програми поки зіпсований.",
        "add змінила AX на 42 (0x2A) і прапорці: ZF тепер 0.",
        "pop cx повернув сімку. На вершині стека — IP, CS, FLAGS.",
        "iret зняла три слова: IP = 7C1F, FLAGS = 0246. ZF та IF знову такі, як до int. AX лишився 42: це результат обробника.",
        "Основна програма продовжилася з інструкції після int і скопіювала результат у BX.",
    ]
    names = {"ax": ("eax", 4), "cx": ("ecx", 4), "bx": ("ebx", 4), "sp": ("sp", 4), "ip": ("ip", 4), "flags": ("fl", 4)}
    roles = {"ax": "аргумент і результат обробника", "cx": "регістр, який треба зберегти", "bx": "копія результату",
             "sp": "вершина стека", "ip": "наступна інструкція", "flags": "прапорці (біт 9 - IF, біт 6 - ZF)"}

    def stack_rows(values, stack):
        sp = int(values["sp"], 16)
        rows = []
        for i, word in enumerate(stack):
            address = sp + 2 * i
            label = {0x7BFE: "FLAGS перерваної програми", 0x7BFC: "CS", 0x7BFA: "IP: куди повернутися",
                     0x7BF8: "збережений CX"}[address]
            rows.append({"address": f"0000:{address:04X}", "value": word, "label": label})
        return rows

    def flags(values):
        value = int(values["fl"], 16)
        return {"IF": value >> 9 & 1, "ZF": value >> 6 & 1}

    scene = build(states, code, notes, order, names, roles, stack_rows, flags=flags, bits=16)
    scene["name"] = "NASM, реальний режим (QEMU)"
    return scene


def avr_scene():
    states = traces("avr")
    code, find = source("avr/int0.asm")
    isr = find("int0_isr:")
    order = [find("cpi r18"), find("sbi PORTD"), find("rjmp int0_isr"), find("push r16", isr), find("in r16", isr),
             find("push r16", find("in r16", isr)), find("inc r17", isr), find("pop r16", isr), find("out SREG", isr),
             find("pop r16", find("out SREG", isr)), find("reti", isr), find("nop"), find("nop", find("nop") + 1),
             find("breq"), find("ldi r19, 1"), find("rjmp done", find("done:"))]
    notes = [
        "Переривання дозволені: SREG = 82, біт I дорівнює 1, біт Z теж 1 (лишився після clr). Далі cpi порівняє r18 з 5.",
        "cpi: r18 = 5, тому Z = 1. Інструкція sbi поставить на PD2 одиницю і створить запит INT0.",
        "Переривання прийнято: процесор поклав у стек адресу повернення 0x0043 (два байти), скинув I (SREG = 02) "
        "і перейшов на вектор за адресою 0x0002. SREG у стек не потрапив.",
        "rjmp із таблиці векторів привів в обробник. Він зберігає r16.",
        "r16 = 03 лежить у стеку. Тепер прапорці можна прочитати в r16.",
        "r16 = SREG = 02. Ще один push зберігає прапорці.",
        "У стеку 4 байти: адреса повернення, старий r16 і SREG. inc зараз зіпсує Z.",
        "r17 = 1, а Z став 0: SREG = 00.",
        "pop повернув у r16 збережені прапорці.",
        "out відновив SREG: знову 02, Z = 1.",
        "pop повернув регістр r16 (03). У стеку лишилася тільки адреса повернення.",
        "reti зняла адресу та встановила I: SREG = 82. Виконується інструкція після sbi.",
        "Перший nop виконано.",
        "Другий nop виконано. breq дивиться на Z.",
        "Z = 1, перехід на мітку equal відбувся.",
        "r19 = 1: переривання не змінило поведінку основної програми.",
    ]
    names = {"pc": ("pc", 4), "sp": ("sp", 4), "sreg": ("sreg", 4), "r16": ("r16", 4), "r17": ("r17", 4),
             "r19": ("r19", 4)}
    roles = {"pc": "адреса інструкції, у словах", "sp": "вершина стека", "sreg": "прапорці (біт 7 - I, біт 1 - Z)",
             "r16": "робочий регістр", "r17": "лічильник переривань", "r19": "підсумок перевірки"}

    def stack_rows(values, stack):
        # stack: байти за адресами 0x08FC..0x08FF; зайняті ті, що вище SP
        sp = int(values["sp"], 16)
        labels = {0x8FF: "адреса повернення, молодший байт", 0x8FE: "адреса повернення, старший байт",
                  0x8FD: "старий r16", 0x8FC: "SREG"}
        return [{"address": f"0x{address:04X}", "value": "  " + stack[address - 0x8FC], "label": labels[address]}
                for address in range(sp + 1, 0x900)]

    scene = build(states, code, notes, order, names, roles, stack_rows, bits=8)
    scene["name"] = "AVR (simavr)"
    return scene


def main():
    write("interrupts-syscall", "syscall: що змінює виклик ядра", [syscall_scene()])
    write("interrupts-iret", "int і iret: стек, прапорці, регістри", [iret_scene()])
    write("interrupts-avr", "Переривання INT0 на ATmega328P", [avr_scene()])


if __name__ == "__main__":
    main()
