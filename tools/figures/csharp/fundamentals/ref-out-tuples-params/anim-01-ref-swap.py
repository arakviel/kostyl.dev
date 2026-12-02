"""Покроково: Swap(ref a, ref b) — x і y є іншими іменами для a і b (tasks/swap-ref.cs)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from matplotlib.patches import FancyArrowPatch, Rectangle  # noqa: E402

from _style import AMBER, BLUE, GREEN, GREY, INK, save_steps  # noqa: E402

MUTED = "#475569"
LINES = ["int temp = x;", "x = y;", "y = temp;"]
# (рядок, a, b, temp, підпис)
STEPS = [
    (None, 1, 2, None, "Swap(ref a, ref b): параметри x і y — інші імена змінних a і b, копій немає."),
    (0, 1, 2, 1, "temp = x: у temp потрапляє значення a, тобто 1."),
    (1, 2, 2, 1, "x = y: y — це b, тому в a записується 2. Змінилася змінна викликача."),
    (2, 2, 1, 1, "y = temp: y — це b, тому в b записується 1."),
    (None, 2, 1, None, "Метод завершено: a = 2, b = 1. Обмін видно викликачу."),
]


def cell(ax, x, y, w, text, fc="white", size=18):
    ax.add_patch(Rectangle((x, y), w, 14, fc=fc, ec=INK, lw=1.5))
    ax.text(x + w / 2, y + 7, text, ha="center", va="center", fontsize=size, fontfamily="DejaVu Sans Mono")


def draw(ax, state):
    line, a, b, temp, caption = state
    ax.text(50, 94, "Swap(ref a, ref b)", ha="center", fontsize=18, fontweight="bold", fontfamily="DejaVu Sans Mono")
    for i, text in enumerate(LINES):
        y = 76 - i * 9
        if i == line:
            ax.add_patch(Rectangle((4, y - 4), 30, 8, fc=AMBER, ec="none"))
        ax.text(5, y, text, fontsize=16, fontfamily="DejaVu Sans Mono", va="center")
    ax.text(48, 80, "викликач", fontsize=13, color=MUTED)
    ax.text(48, 66, "a", fontsize=17, fontfamily="DejaVu Sans Mono", va="center"); cell(ax, 54, 59, 12, str(a), GREEN)
    ax.text(72, 66, "b", fontsize=17, fontfamily="DejaVu Sans Mono", va="center"); cell(ax, 78, 59, 12, str(b), GREEN)
    ax.text(48, 46, "метод", fontsize=13, color=MUTED)
    ax.text(48, 34, "x", fontsize=17, fontfamily="DejaVu Sans Mono", va="center")
    ax.text(72, 34, "y", fontsize=17, fontfamily="DejaVu Sans Mono", va="center")
    for cx in (54, 78):
        ax.add_patch(FancyArrowPatch((cx + 6, 41), (cx + 6, 58), arrowstyle="-|>", mutation_scale=16, lw=2, color="#16A34A"))
    ax.text(48, 22, "temp", fontsize=15, fontfamily="DejaVu Sans Mono", va="center")
    cell(ax, 62, 15, 12, "" if temp is None else str(temp), AMBER if temp is not None else "white")
    ax.text(50, 6, caption, ha="center", va="center", fontsize=13.5,
            bbox=dict(fc=AMBER, ec="none", boxstyle="round,pad=0.5"))


steps = [(s, 4.0) for s in STEPS]
steps[-1] = (STEPS[-1], 5.5)
save_steps(__file__, steps, draw, poster=-1)
