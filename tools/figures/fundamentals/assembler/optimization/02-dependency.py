"""Чотири множення: ланцюжок залежностей і незалежні (latency 3 такти, новий старт щотакту)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import BLUE, GREEN, box, canvas, save

fig, ax = canvas(12, 5.6)
W, X0 = 5.6, 28


def block(top, rows, title, total):
    ax.text(0, top + 8, title, fontsize=14, fontweight="bold", va="center")
    for c in range(12):
        ax.text(X0 + c * W + W / 2, top + 2, str(c + 1), ha="center", va="center", fontsize=11, color="#475569")
    ax.text(X0 - 1.5, top + 2, "такт", ha="right", va="center", fontsize=11, color="#475569")
    for i, (code, start, color) in enumerate(rows):
        y = top - 6 - i * 7.6
        ax.text(X0 - 1.5, y + 2.6, code, ha="right", va="center", fontsize=12, fontfamily="DejaVu Sans Mono")
        box(ax, X0 + start * W + 0.4, y + 0.3, 3 * W - 0.8, 4.6, "множення", fc=color, size=11)
    ax.text(100, top + 8, total, ha="right", va="center", fontsize=13)


block(86, [("imul rax, r8", i * 3, BLUE) for i in range(4)], "Ланцюжок: кожне чекає на RAX", "12 тактів")
block(38, [(f"imul {r}, r8", i, GREEN) for i, r in enumerate(["rax", "r9", "r10", "r11"])],
      "Незалежні: кожне має свій регістр", "6 тактів")
save(fig, __file__)
