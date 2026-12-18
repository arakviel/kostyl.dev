"""Масив із чотирьох елементів і число limit поруч: індекс 4 потрапляє на limit."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[5] / "tools/figures"))
from _style import *  # noqa: F401,F403
from _style import AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save

fig, ax = canvas(13, 4.6)
ax.text(50, 96, "Структура Order після виклику twice (по 8 байтів у комірці)", ha="center", fontsize=13, weight="bold")
cells = [("items[0]", "20", BLUE), ("items[1]", "40", BLUE), ("items[2]", "60", BLUE), ("items[3]", "80", BLUE), ("limit", "200", RED)]
for i, (name, v, c) in enumerate(cells):
    x = 3 + i * 19
    box(ax, x, 40, 17, 22, f"{v}", fc=c, mono=True, size=15)
    ax.text(x + 8.5, 70, name, ha="center", fontsize=12, family="DejaVu Sans Mono")
    ax.text(x + 8.5, 31, f"RDI + {i * 8}", ha="center", fontsize=11, family="DejaVu Sans Mono")
arrow(ax, 12, 16, 12, 28)
ax.text(12, 8, "r8 = 0", ha="center", fontsize=11, family="DejaVu Sans Mono")
arrow(ax, 88, 16, 88, 28, color="#DC2626")
ax.text(88, 8, "r8 = 4: jg done не виходить", ha="center", fontsize=11, family="DejaVu Sans Mono")
ax.text(50, 94, "", fontsize=1)
save(fig, __file__)
