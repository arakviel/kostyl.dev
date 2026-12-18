"""Цикл із передумовою (while) і з післяумовою (do-while)."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import *  # noqa: E402,F403

fig, ax = canvas(11.5, 5.6)
ax.text(24, 97, "while, for: умова перед тілом", ha="center", fontsize=13.5, fontweight="bold")
ax.text(76, 97, "do-while: умова після тіла", ha="center", fontsize=13.5, fontweight="bold")

box(ax, 12, 74, 24, 11, "check:  cmp", fc=BLUE, mono=True)
box(ax, 12, 52, 24, 11, "jle finish", fc=AMBER, mono=True)
box(ax, 12, 30, 24, 11, "тіло циклу", fc=GREEN)
box(ax, 12, 8, 24, 11, "finish:", fc=GREY, mono=True)
arrow(ax, 24, 73, 24, 64)
arrow(ax, 24, 51, 24, 42)
ax.plot([12, 5, 5], [35.5, 35.5, 79.5], color=INK, lw=1.6)
arrow(ax, 5, 79.5, 11.3, 79.5)
ax.text(3, 57, "jmp check", rotation=90, ha="center", va="center", fontsize=12, fontfamily="DejaVu Sans Mono")
ax.plot([37, 43, 43], [57.5, 57.5, 13.5], color=INK, lw=1.6)
arrow(ax, 43, 13.5, 36.7, 13.5)
ax.text(45, 35, "вихід", rotation=90, ha="center", va="center", fontsize=12)

box(ax, 64, 74, 24, 11, "body:", fc=GREY, mono=True)
box(ax, 64, 52, 24, 11, "тіло циклу", fc=GREEN)
box(ax, 64, 30, 24, 11, "cmp + jg body", fc=AMBER, mono=True)
box(ax, 64, 8, 24, 11, "далі", fc=GREY)
arrow(ax, 76, 73, 76, 64)
arrow(ax, 76, 51, 76, 42)
arrow(ax, 76, 29, 76, 20)
ax.plot([89, 95, 95], [35.5, 35.5, 79.5], color=INK, lw=1.6)
arrow(ax, 95, 79.5, 88.7, 79.5)
ax.text(97.5, 57, "назад", rotation=90, ha="center", va="center", fontsize=12)
save(fig, __file__)
