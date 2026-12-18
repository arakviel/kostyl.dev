import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import *  # noqa: E402,F403

fig, ax = canvas(11, 3.6)
rows = [("7", "0000 0111", "07", GREEN), ("інвертувати всі біти", "1111 1000", "F8", AMBER), ("додати 1:  це −7", "1111 1001", "F9", RED)]
for i, (label, bits, hexa, color) in enumerate(rows):
    y = 70 - i * 32
    ax.text(30, y + 10, label, ha="right", va="center", fontsize=15)
    box(ax, 34, y, 30, 20, bits, fc=color, mono=True, size=19)
    box(ax, 68, y, 14, 20, "0x" + hexa, fc="white", mono=True, size=16)
arrow(ax, 49, 68.5, 49, 59)
arrow(ax, 49, 36.5, 49, 27)
ax.text(49, -4, "у 64 бітах: FFFF FFFF FFFF FFF9", ha="center", va="center", fontsize=13, fontfamily="DejaVu Sans Mono")
save(fig, __file__)
