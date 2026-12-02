"""Передача параметрів за значенням: копія числа і копія посилання (by-value.cs)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from matplotlib.patches import FancyArrowPatch, Rectangle  # noqa: E402

from _style import AMBER, BLUE, GREEN, GREY, INK, RED, canvas, save  # noqa: E402

MUTED = "#475569"
fig, ax = canvas(15, 6.0)


def frame(x, y, w, h, title, fc):
    ax.add_patch(Rectangle((x, y), w, h, fc="white", ec=INK, lw=1.3))
    ax.add_patch(Rectangle((x, y + h - 7), w, 7, fc=fc, ec=INK, lw=1.3))
    ax.text(x + w / 2, y + h - 3.5, title, ha="center", va="center", fontsize=11.5, fontfamily="DejaVu Sans Mono")


def cell(x, y, w, text, fc="white"):
    ax.add_patch(Rectangle((x, y), w, 9, fc=fc, ec=INK, lw=1.1))
    ax.text(x + w / 2, y + 4.5, text, ha="center", va="center", fontsize=11.5, fontfamily="DejaVu Sans Mono")


def link(x1, y1, x2, y2, color=INK):
    ax.add_patch(FancyArrowPatch((x1, y1), (x2, y2), arrowstyle="-|>", mutation_scale=14, lw=1.4, color=color))


# ліва половина: int
ax.text(23, 96, "int: копія значення", ha="center", fontsize=14, fontweight="bold")
frame(3, 50, 18, 38, "виклик", GREY)
ax.text(5, 74, "x", fontsize=12, fontfamily="DejaVu Sans Mono", va="center"); cell(10, 69.5, 9, "5")
frame(26, 50, 20, 38, "Increment", BLUE)
ax.text(28, 74, "n", fontsize=12, fontfamily="DejaVu Sans Mono", va="center"); cell(35, 69.5, 9, "6", AMBER)
link(14.5, 66, 39.5, 66, "#D97706")
ax.text(36, 59, "копія", ha="center", fontsize=11, color="#B45309")
ax.text(23, 38, "n++ змінює лише копію;\nx лишається 5", ha="center", fontsize=12, linespacing=1.4)

ax.plot([50, 50], [8, 92], color="#CBD5E1", lw=1.2)

# права половина: масив
ax.text(77, 96, "int[]: копія посилання", ha="center", fontsize=14, fontweight="bold")
frame(53, 50, 18, 38, "виклик", GREY)
ax.text(55, 74, "data", fontsize=12, fontfamily="DejaVu Sans Mono", va="center"); cell(62, 69.5, 7, "•", GREEN)
frame(75, 50, 18, 38, "Fill", BLUE)
ax.text(77, 74, "items", fontsize=12, fontfamily="DejaVu Sans Mono", va="center"); cell(85, 69.5, 7, "•", GREEN)
# масив у купі
for i, v in enumerate([0, 0, 0]):
    cell(70 + i * 7, 26, 7, str(v), BLUE)
ax.text(80.5, 38, "масив у купі", ha="center", fontsize=11, color=MUTED)
link(65.5, 69, 74, 36, INK)
link(88.5, 69, 86, 36, INK)
ax.text(77, 10, "обидва посилання ведуть до одного масиву:\nелементи змінено, але items = [9, 9, 9]\nзмінює лише копію посилання", ha="center",
        fontsize=11.5, linespacing=1.4)
ax.set_ylim(0, 100)
save(fig, __file__)
