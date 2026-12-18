"""Три інструкції без конвеєра і з конвеєром (схема)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, box, canvas, save

STAGES = [("вибірка", BLUE), ("декод.", AMBER), ("викон.", GREEN), ("запис", GREY)]
fig, ax = canvas(12, 5.2)
W, X0 = 6.6, 17


def block(top, starts, title, total):
    ax.text(0, top + 9, title, fontsize=14, fontweight="bold", va="center")
    for c in range(12):
        ax.text(X0 + c * W + W / 2, top + 2.5, str(c + 1), ha="center", va="center", fontsize=11, color="#475569")
    ax.text(X0 - 1.5, top + 2.5, "такт", ha="right", va="center", fontsize=11, color="#475569")
    for i, start in enumerate(starts):
        y = top - 7 - i * 8.5
        ax.text(X0 - 1.5, y + 3, f"інструкція {i + 1}", ha="right", va="center", fontsize=12)
        for s, (name, color) in enumerate(STAGES):
            box(ax, X0 + (start + s) * W + 0.45, y + 0.4, W - 0.9, 5.2, name, fc=color, size=10)
    ax.text(100, top + 9, f"{total} тактів", ha="right", va="center", fontsize=13)


block(84, [0, 4, 8], "Без конвеєра", 12)
block(36, [0, 1, 2], "З конвеєром", 6)
save(fig, __file__)
