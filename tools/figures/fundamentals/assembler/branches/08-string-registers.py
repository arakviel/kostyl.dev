"""Регістри рядкових інструкцій."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import *  # noqa: E402,F403

fig, ax = canvas(11.5, 5)
box(ax, 2, 66, 17, 16, "RSI\nджерело", fc=BLUE, size=13.5)
box(ax, 2, 20, 17, 16, "RDI\nприймач", fc=GREEN, size=13.5)
for i in range(5):
    box(ax, 30 + i * 9, 68, 8, 12, "", fc=BLUE)
    box(ax, 30 + i * 9, 22, 8, 12, "", fc=GREEN)
ax.text(52, 87, "блок, який читають", ha="center", fontsize=12.5)
ax.text(52, 11, "блок, у який пишуть (або з яким порівнюють)", ha="center", fontsize=12.5)
arrow(ax, 20, 74, 29, 74)
arrow(ax, 20, 28, 29, 28)
box(ax, 80, 66, 18, 16, "RAX\nзначення", fc=AMBER, size=13.5)
box(ax, 80, 20, 18, 16, "RCX\nлічильник", fc=AMBER, size=13.5)
box(ax, 30, 43, 44, 15, "один крок: дія з елементом,\nпотім RSI та RDI зсуваються, RCX − 1", fc=GREY, size=12.5)
ax.text(89, 50, "DF = 0: адреси +\nDF = 1: адреси −", ha="center", va="center", fontsize=12)
save(fig, __file__)
