"""Байти секції .data з data.asm (значення та зміщення з лістингів ml64 і nasm)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, RED, box, canvas, plt, save

groups = [
    ("flags  BYTE 1, 0, 1, 1", RED, "01 00 01 01"),
    ("numbers  DWORD 10, 20, 30, 40", BLUE, "0A 00 00 00 14 00 00 00 1E 00 00 00 28 00 00 00"),
    ('greeting  BYTE "Hello", 0', GREEN, "48 65 6C 6C 6F 00"),
    ("filled  WORD 5 DUP(0FFh)", AMBER, "FF 00 FF 00 FF 00 FF 00 FF 00"),
]
cells = [(value, color) for _, color, data in groups for value in data.split()]
PER_ROW = 12
fig, ax = canvas(11, 4.2)
width = 7.2
for i, (value, color) in enumerate(cells):
    row, col = divmod(i, PER_ROW)
    y = 68 - row * 25
    box(ax, 9 + col * width, y, width - 1.2, 14, value, fc=color, mono=True, size=12)
    if col == 0:
        ax.text(3.5, y + 7, f"+{i}", ha="center", va="center", fontsize=12)
ax.text(3.5, 92, "зміщення", ha="center", va="center", fontsize=11)
for i, (label, color, _) in enumerate(groups):
    x = 4 + (i % 2) * 48
    y = 8 if i < 2 else -4
    box(ax, x, y, 3, 6, "", fc=color)
    ax.text(x + 5, y + 3, label, ha="left", va="center", fontsize=11, fontfamily="DejaVu Sans Mono")
ax.set_ylim(-7, 100)
save(fig, __file__)
plt.close(fig)
