"""calc 3 * 4: shell розкриває * у імена файлів до запуску програми (practice/calc.cs у папці з a.txt, b.txt, c.txt)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from matplotlib.patches import FancyArrowPatch, Rectangle  # noqa: E402

from _style import AMBER, BLUE, GREEN, GREY, INK, RED, canvas, save  # noqa: E402

MUTED = "#475569"
fig, ax = canvas(15, 5.8)


def cells(x, y, items, fc, w=12):
    for i, t in enumerate(items):
        ax.add_patch(Rectangle((x + i * w, y), w, 9, fc=fc, ec=INK, lw=1.1))
        ax.text(x + i * w + w / 2, y + 4.5, t, ha="center", va="center", fontsize=11, fontfamily="DejaVu Sans Mono")
        ax.text(x + i * w + w / 2, y - 3.5, f"[{i}]", ha="center", fontsize=9.5, color=MUTED)


ax.text(2, 94, "calc 3 * 4", fontsize=15, fontfamily="DejaVu Sans Mono", fontweight="bold")
ax.text(2, 86, "* розкрито в імена файлів поточної папки: a.txt b.txt c.txt calc.cs", fontsize=12, color=MUTED)
ax.text(2, 74, "shell передає", fontsize=12, va="center")
cells(22, 70, ["3", "a.txt", "b.txt", "c.txt", "calc.cs", "4"], RED, w=11.5)
ax.text(22, 60, "args.Length = 6: програма чекала 3 аргументи і друкує використання, код виходу 2", fontsize=12,
        va="center")

ax.text(2, 40, "calc 3 '*' 4", fontsize=15, fontfamily="DejaVu Sans Mono", fontweight="bold")
ax.text(2, 32, "лапки забороняють shell розкривати *", fontsize=12, color=MUTED)
ax.text(2, 20, "shell передає", fontsize=12, va="center")
cells(22, 16, ["3", "*", "4"], GREEN, w=11.5)
ax.text(22, 6, "args.Length = 3, результат 12, код виходу 0", fontsize=12, va="center")
ax.set_ylim(0, 100)
save(fig, __file__)
