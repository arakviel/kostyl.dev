"""Байти змінних delta, year, visits, total у пам'яті (дамп із дебагера)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, RED, box, canvas, plt, save

fig, ax = canvas(12, 3.4)
groups = [
    ("delta = -5", "BYTE", ["FB"], RED),
    ("year = 2026 = 0x07EA", "WORD", ["EA", "07"], BLUE),
    ("visits = 100000 = 0x000186A0", "DWORD", ["A0", "86", "01", "00"], GREEN),
    ("total = 5000000000 = 0x000000012A05F200", "QWORD", ["00", "F2", "05", "2A", "01", "00", "00", "00"], AMBER),
]
w = 6.4
index = 0
for i, (title, size, cells, color) in enumerate(groups):
    start = 2 + index * w
    for value in cells:
        x = 2 + index * w
        box(ax, x + 0.4, 36, w - 1.4, 22, value, fc=color, mono=True, size=13)
        ax.text(x + w / 2 - 0.3, 27, f"+{index}", ha="center", va="center", fontsize=10)
        index += 1
    middle = start + len(cells) * w / 2
    ax.text(middle, 66, size, ha="center", va="center", fontsize=11, fontweight="bold")
    y = 93 if i in (0, 2) else 80
    x_text = max(middle, 9) if i == 0 else middle
    ax.text(x_text, y, title, ha="center", va="center", fontsize=11)
ax.text(2, 8, "зміщення в байтах від delta; молодший байт числа лежить за меншою адресою (little-endian)",
        ha="left", va="center", fontsize=11)
save(fig, __file__)
plt.close(fig)
