#!/usr/bin/env python3
"""traces-avr.txt -> public/asm-viz/avr-flags.json та avr-stack.json (лекція 11).

Значення регістрів і стека беруться лише з traces-avr.txt (simavr + avr-gdb), тут додаються код і пояснення.
"""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from build import write  # noqa: E402

ROOT = Path(__file__).resolve().parents[2]
SAMPLES = ROOT / "samples/assembler/fundamentals/11-avr/avr"

FLAG_NOTES = [
    "Після скидання регістри та SREG дорівнюють 0. Підсвічена інструкція виконається наступною.",
    "ldi поклав у r16 число 200. ldi прапорців не змінює.",
    "ldi поклав у r17 число 100.",
    "add: 200 + 100 = 300, а в байт вміщується лише 300 − 256 = 44. C = 1: було перенесення з біта 7.",
    "ldi завантажив 100. Прапорець C досі 1: пересилання даних прапорців не чіпають.",
    "add: 100 + 100 = 200. Без знака все вміщується, C = 0. Зі знаком 200 читається як −56: V = 1 (переповнення), "
    "N = 1 (старший біт), S = N xor V = 0.",
    "ldi поклав 5. SREG не змінився.",
    "subi: 5 − 5 = 0, тому Z = 1.",
    "ldi поклав 3.",
    "cpi порівняв 3 з 10: обчислив 3 − 10, але r16 лишився 3. C = 1 (без знака 3 менше), N = 1, S = 1 (зі знаком теж "
    "менше), H = 1 (позика з молодшої тетради).",
    "ldi поклав 255.",
    "inc: 255 + 1 = 0, Z = 1. Прапорець C лишився 1: inc і dec його не змінюють.",
    "ldi поклав 0x0F.",
    "ldi поклав 1 у r17.",
    "add: 0x0F + 0x01 = 0x10. H = 1: перенесення з біта 3 у біт 4. Решта прапорців скинуті.",
]

STACK_NOTES = [
    "Після скидання SP = 0x08FF (RAMEND) уже на ATmega328P, але програма все одно задає його явно.",
    "ldi поклав у r16 молодший байт RAMEND: 0xFF.",
    "out SPL записав молодший байт покажчика стека.",
    "ldi поклав у r16 старший байт: 0x08.",
    "out SPH: SP = 0x08FF. Стек порожній.",
    "ldi поклав у r16 аргумент 7.",
    "ldi поклав у r17 число 0x55, яке треба зберегти.",
    "rcall поклав у стек адресу повернення — слово 7, 2 байти — і перейшов на triple. SP зменшився на 2: "
    "молодший байт (07) лежить за більшою адресою.",
    "push r17 записав 0x55 за адресою SP = 0x08FD і зменшив SP. SP вказує на вільну комірку, а не на вершину, як RSP.",
    "mov скопіював r16 у r17: тепер r17 можна використати, бо його значення збережене.",
    "add: r16 = 14.",
    "add: r16 = 21.",
    "pop спершу збільшив SP, потім прочитав байт: r17 знову 0x55. Сам байт у пам'яті лишився, але стеку він не належить.",
    "ret зняв 2 байти адреси, SP повернувся на 0x08FF, виконання триває зі слова 7.",
    "mov скопіював результат 21 у r18.",
]


def lines(file, name):
    for line in (ROOT / "tools/asm-viz" / file).read_text(encoding="utf-8").splitlines():
        if line.startswith(name + "|"):
            yield [int(v) for v in line.split("|")[1].split()]


def code_of(name):
    """Код файлу та відповідність «адреса у словах -> номер рядка»."""
    code = (SAMPLES / name).read_text(encoding="utf-8").rstrip().splitlines()
    where, address = {}, 0
    for i, text in enumerate(code):
        if text.startswith("    ") and not text.strip().startswith((".", ";")):
            where[address] = i
            address += 1            # усі інструкції цих прикладів займають одне слово
    return code, where


def steps_of(states, names, notes, where, stack=None):
    assert len(states) == len(notes), (len(states), len(notes))
    steps, previous, before = [], None, None
    for values, note in zip(states, notes):
        pc, regs = values[0], {n: f"{v:016x}" for n, v in zip(names, values[1:])}
        changed = [n for n in names if previous and regs[n] != previous[n]]
        previous = regs
        step = {"line": where[pc], "note": note, "regs": regs, "changed": changed}
        if stack:
            sp, memory = stack(values)
            rows = []
            for address in range(0x08FF, sp, -1):       # від дна до вершини
                byte = memory[address - 0x08FD]
                label = {0x08FF: "адреса повернення, молодший байт", 0x08FE: "адреса повернення, старший байт",
                         0x08FD: "збережений r17"}[address]
                rows.append({"address": f"0x{address:04X}", "value": f"{byte:016x}", "label": label,
                             "changed": before is not None and address - 0x08FD not in before})
            before = {a - 0x08FD for a in range(0x08FF, sp, -1)}
            step["stack"] = rows[::-1]                  # верхній рядок — вершина
        steps.append(step)
    return steps


def main():
    code, where = code_of("flags.asm")
    states = [[pc, r16, r17, sreg] for pc, r16, r17, sreg in lines("traces-avr.txt", "flags")]
    scene = {"id": "avr", "name": "AVR (ATmega328P)", "code": code, "bits": 8, "signedWidth": 8, "hexWidth": 2, "flagsName": "SREG",
             "roles": {"r16": "результат", "r17": "другий операнд", "sreg": "прапорці I T H S V N Z C"},
             "steps": steps_of(states, ("r16", "r17", "sreg"), FLAG_NOTES, where)}
    write("avr-flags", "Прапорці SREG після інструкцій", [scene])

    code, where = code_of("stack.asm")
    states = [[v[0], v[1], v[2], v[3], v[5], *v[6:]] for v in lines("traces-avr.txt", "stack")]
    scene = {"noSigned": True, "hexWidth": 4, "flagsName": "SREG", "id": "avr", "name": "AVR (ATmega328P)", "code": code,
             "roles": {"r16": "аргумент і результат", "r17": "треба зберегти", "r18": "копія результату",
                       "sp": "покажчик стека"},
             "steps": steps_of(states, ("r16", "r17", "r18", "sp"), STACK_NOTES, where,
                               stack=lambda v: (v[4], v[5:8]))}
    write("avr-stack", "rcall, push, pop і ret крок за кроком", [scene])


if __name__ == "__main__":
    main()
