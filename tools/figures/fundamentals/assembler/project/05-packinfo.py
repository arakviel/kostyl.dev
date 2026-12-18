"""Розкладка PackInfo: зміщення полів, які знають і C++, і асемблер."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(12, 3.9)
unit, x0 = 3.8, 3
fields = [("original", 0, 8, BLUE), ("packed", 8, 8, GREEN), ("checksum", 16, 4, AMBER), ("permille", 20, 4, GREY)]
for name, off, size, color in fields:
    x = x0 + off * unit
    w = size * unit - 0.6
    box(ax, x, 56, w, 22, name, fc=color, size=12.5)
    ax.text(x + 0.2, 86, f"+{off}", fontsize=11.5, family="DejaVu Sans Mono", va="center")
    ax.text(x + w / 2, 49, f"{size} байтів", ha="center", va="top", fontsize=11)
ax.text(x0 + 24 * unit - 0.6, 97, "разом 24 байти", fontsize=11.5, ha="right", va="center")
ax.text(3, 22, "INFO_ORIGINAL equ 0     INFO_PACKED equ 8\nINFO_CHECKSUM equ 16   INFO_PERMILLE equ 20", fontsize=11.5,
        family="DejaVu Sans Mono", va="center", linespacing=1.5)
save(fig, __file__)
