import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save

# Реальний режим і AVR - значення з трасування boot/iret.asm та avr/int0.asm
fig, ax = canvas(12.5, 5.6)

def stack(x, w, title, rows, note):
    ax.text(x + w / 2, 97, title, ha="center", fontsize=14, fontweight="bold")
    y = 82
    for name, value, color in rows:
        box(ax, x, y, w, 8.6, f"{name}   {value}".strip(), fc=color, size=12)
        y -= 10
    ax.text(x + w / 2, y + 3, note, ha="center", va="top", fontsize=12, linespacing=1.4)
    ax.text(x + w / 2, 7, "вершина стека - знизу", ha="center", fontsize=10.5, color="#475569")

stack(2, 26, "Реальний режим", [("FLAGS", "0246", AMBER), ("CS", "0000", BLUE), ("IP", "7C1F", BLUE)],
      "6 байтів\nповернення: iret")
stack(34, 32, "64-бітний режим", [("SS", "", GREY), ("RSP перерваної програми", "", GREY), ("RFLAGS", "", AMBER),
                                  ("CS", "", BLUE), ("RIP", "", BLUE), ("код помилки (деякі)", "", RED)],
      "5 або 6 слів по 8 байтів\nповернення: iretq")
stack(72, 26, "AVR", [("PC, молодший байт", "43", BLUE), ("PC, старший байт", "00", BLUE)],
      "2 байти, прапорців немає\nповернення: reti")
save(fig, __file__)
