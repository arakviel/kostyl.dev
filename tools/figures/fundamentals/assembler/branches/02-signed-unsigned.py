"""Той самий байт на двох числових прямих: зі знаком і без знака."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import *  # noqa: E402,F403

fig, ax = canvas(11.5, 4.4)


def line(y, title, marks, fc):
    ax.text(1, y + 17, title, fontsize=13.5, fontweight="bold")
    ax.add_patch(Rectangle((4, y - 1), 92, 2, fc=fc, ec="none"))
    for x, hx, value, hl in marks:
        ax.plot([x, x], [y - 4, y + 4], color=INK, lw=1.4)
        ax.text(x, y + 9, hx, ha="center", va="center", fontsize=12.5, fontfamily="DejaVu Sans Mono",
                bbox=dict(fc=AMBER if hl else "white", ec="none", pad=2.5))
        ax.text(x, y - 10, value, ha="center", va="center", fontsize=13, fontweight="bold" if hl else "normal")


line(66, "Зі знаком (jg, jl): найбільше — 7F",
     [(4, "80", "−128", False), (27, "C0", "−64", False), (49, "FF", "−1", True), (54.5, "00", "0", False),
      (60, "01", "1", True), (96, "7F", "127", False)], BLUE)
line(20, "Без знака (ja, jb): найбільше — FF",
     [(4, "00", "0", False), (10, "01", "1", True), (50, "7F", "127", False), (56, "80", "128", False),
      (96, "FF", "255", True)], GREEN)
save(fig, __file__)
