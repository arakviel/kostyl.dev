"""Як структури передаються за значенням."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, INK, RED, box, canvas, save  # noqa: E402

fig, ax = canvas(12.5, 5.4)
ax.text(35, 96, "Windows x64", ha="center", fontsize=14, weight="bold")
ax.text(70, 96, "System V AMD64", ha="center", fontsize=14, weight="bold")
rows = [
    ("параметр,\n8 байтів\nPoint {int, int}", "уся структура\nв одному регістрі", "уся структура\nв одному регістрі", BLUE),
    ("параметр,\n16 байтів\nSpan {ll, ll}", "копія в стеку,\nв регістрі її адреса", "два 8-байтні слова\nу двох регістрах", AMBER),
    ("результат,\n8 байтів", "RAX", "RAX", BLUE),
    ("результат,\n16 байтів", "RCX: адреса для запису,\nвона ж у RAX", "RAX і RDX", AMBER),
]
for i, (what, win, lin, color) in enumerate(rows):
    y = 72 - i * 21
    box(ax, 1, y, 17, 17, what, fc=GREY, size=11)
    box(ax, 20, y, 30, 17, win, fc=color, size=11)
    box(ax, 55, y, 30, 17, lin, fc=color, size=11)
save(fig, __file__)
