#!/usr/bin/env python3
"""traces-ports.txt -> public/asm-viz/ports-pins.json (лекція 9).

Значення регістрів беруться лише з traces-ports.txt (simavr + avr-gdb), тут додаються код і пояснення.
"""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from build import write  # noqa: E402

ROOT = Path(__file__).resolve().parents[2]
SOURCE = ROOT / "samples/assembler/fundamentals/09-ports/avr/pins.asm"
NAMES = ("pinb", "ddrb", "portb", "r16")

NOTES = [
    "Одразу після скидання всі три регістри порту дорівнюють 0: усі виводи порту B — входи без підтяжки.",
    "ldi поклав у r16 маску 0000 0011. Порт ще не змінився.",
    "out DDRB: біти 0 і 1 стали одиницями, тому PB0 і PB1 тепер виходи. На них поки низький рівень.",
    "ldi поклав у r16 маску 0000 0101.",
    "out PORTB: на виході PB0 з’явилася 1, а на вході PB2 увімкнулася підтяжка. PINB читає обидві одиниці.",
    "ldi поклав у r16 маску 0000 0010: лише біт 1.",
    "out PINB: запис 1 у PINB не змінює входи, а перемикає відповідний біт PORTB. PB1 став 1.",
    "cbi PORTB, 0 скинув лише біт 0: на виході PB0 тепер 0, решта не змінилася.",
    "cbi PORTB, 2 вимкнув підтяжку PB2. Вхід повис у повітрі: на справжній платі PINB2 показав би випадковий рівень, "
    "симулятор лишає 1.",
    "sbi DDRB, 2 зробив PB2 виходом. PORTB2 = 0, тому на виводі низький рівень і PINB2 читає 0.",
]


def main():
    states = []
    for line in (ROOT / "tools/asm-viz/traces-ports.txt").read_text(encoding="utf-8").splitlines():
        if not line.startswith("#"):
            states.append([f"{int(v, 16):016x}" for v in line.split("|")[1].split()])
    code = SOURCE.read_text(encoding="utf-8").rstrip().splitlines()
    skip = (".", ";")
    instr = [i for i, t in enumerate(code) if t.startswith("    ") and not t.strip().startswith(skip)]
    assert len(states) == len(NOTES), (len(states), len(NOTES))
    steps, previous = [], None
    for i, (values, note) in enumerate(zip(states, NOTES)):
        regs = dict(zip(NAMES, values))
        changed = [r for r in NAMES if previous and regs[r] != previous[r]]
        previous = regs
        # підсвічена інструкція виконається наступною
        steps.append({"line": instr[i], "note": note, "regs": regs, "changed": changed})
    roles = {"pinb": "рівні на виводах", "ddrb": "напрямок (1 — вихід)", "portb": "значення або підтяжка",
             "r16": "маска"}
    scene = {"id": "avr", "name": "AVR (ATmega328P)", "code": code, "roles": roles, "bits": 8, "steps": steps}
    write("ports-pins", "Регістри порту B крок за кроком", [scene])


if __name__ == "__main__":
    main()
