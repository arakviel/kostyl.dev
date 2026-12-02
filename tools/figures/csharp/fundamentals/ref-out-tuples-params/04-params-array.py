"""params: виклик Sum(1, 2, 3) — компілятор збирає аргументи в масив (params-forms.cs)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from matplotlib.patches import FancyArrowPatch, Rectangle  # noqa: E402

from _style import AMBER, BLUE, GREEN, GREY, INK, canvas, save  # noqa: E402

MUTED = "#475569"
fig, ax = canvas(15, 5.4)
ROWS = [
    ("Sum()", [], "порожній масив: Length = 0", GREY),
    ("Sum(5)", [5], "масив з одного елемента", BLUE),
    ("Sum(1, 2, 3)", [1, 2, 3], "новий масив з трьох елементів", BLUE),
    ("Sum(ready)", None, "готовий масив передається як є, без копіювання", GREEN),
]
ax.text(2, 96, "виклик", fontsize=12.5, fontweight="bold")
ax.text(26, 96, "що отримує numbers", fontsize=12.5, fontweight="bold")
for r, (call, vals, note, fc) in enumerate(ROWS):
    y = 78 - r * 20
    ax.text(2, y + 5, call, fontsize=13.5, fontfamily="DejaVu Sans Mono", va="center")
    if vals is None:
        ax.add_patch(Rectangle((26, y), 9, 10, fc=GREEN, ec=INK, lw=1.2))
        ax.text(30.5, y + 5, "•", ha="center", va="center", fontsize=14)
        ax.text(38, y + 5, "посилання на масив ready", va="center", fontsize=12)
        ax.text(74, y + 5, note, va="center", fontsize=11, color=MUTED)
        continue
    for i, v in enumerate(vals):
        ax.add_patch(Rectangle((26 + i * 9, y), 9, 10, fc=fc, ec=INK, lw=1.2))
        ax.text(30.5 + i * 9, y + 5, str(v), ha="center", va="center", fontsize=14, fontfamily="DejaVu Sans Mono")
    if not vals:
        ax.add_patch(Rectangle((26, y), 9, 10, fc="white", ec=INK, lw=1.2, ls="--"))
    ax.text(74, y + 5, note, va="center", fontsize=11, color=MUTED)
ax.text(2, 4, "params — позначка для компілятора: метод отримує звичайний int[], а масив створює компілятор у місці виклику",
        fontsize=11.5, color="#B45309")
ax.set_ylim(0, 100)
save(fig, __file__)
