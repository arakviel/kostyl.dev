"""Складена умова (y % 4 == 0 && y % 100 != 0) || y % 400 == 0 як ланцюжок переходів."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import *  # noqa: E402,F403

fig, ax = canvas(11.5, 6.2)
box(ax, 3, 80, 34, 14, "y % 4 == 0 ?", fc=BLUE, mono=True, size=14)
box(ax, 3, 49, 34, 14, "y % 100 != 0 ?", fc=BLUE, mono=True, size=14)
box(ax, 3, 18, 34, 14, "y % 400 == 0 ?", fc=BLUE, mono=True, size=14)
box(ax, 68, 80, 29, 14, "common_year\nRAX = 365", fc=GREY, mono=True, size=13)
box(ax, 68, 18, 29, 14, "leap_year\nRAX = 366", fc=GREEN, mono=True, size=13)
arrow(ax, 38, 87, 67, 87)
ax.text(52, 90.5, "ні: jnz", ha="center", fontsize=12.5)
arrow(ax, 20, 79, 20, 65)
ax.text(22, 71.5, "так: далі", fontsize=12.5)
arrow(ax, 38, 53, 67, 31)
ax.text(54, 45, "так: jne", ha="left", fontsize=12.5)
arrow(ax, 20, 48, 20, 34)
ax.text(22, 40.5, "ні: далі", fontsize=12.5)
arrow(ax, 38, 25, 67, 25)
ax.text(52, 19.5, "так", ha="center", fontsize=12.5)
ax.plot([20, 20, 99, 99], [17, 8, 8, 87], color=INK, lw=1.6)
arrow(ax, 99, 87, 97.6, 87)
ax.text(48, 2.5, "ні: jne common_year", ha="center", fontsize=12.5)
save(fig, __file__)
