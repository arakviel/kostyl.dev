import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import *  # noqa: E402,F403

fig, ax = canvas(12, 4.6)
box(ax, 1, 68, 17, 20, "calc.asm\nваші інструкції", fc=AMBER)
box(ax, 1, 14, 17, 20, "main.cpp\nкод на C++", fc=BLUE)
box(ax, 26, 68, 17, 20, "асемблер\nml64 / nasm", fc=GREY, weight="bold")
box(ax, 26, 14, 17, 20, "компілятор C++\ncl / g++", fc=GREY, weight="bold")
box(ax, 51, 68, 17, 20, "calc.obj\nмашинний код", fc=GREEN)
box(ax, 51, 14, 17, 20, "main.obj\nмашинний код", fc=GREEN)
box(ax, 70, 41, 12, 20, "лінкер\nlink / ld", fc=GREY, weight="bold")
box(ax, 87, 41, 12, 20, "app.exe\nабо app", fc=GREEN, weight="bold")
for y in (78, 24):
    arrow(ax, 19, y, 25, y)
    arrow(ax, 44, y, 50, y)
arrow(ax, 68.5, 76, 74, 62)
arrow(ax, 68.5, 26, 74, 40)
arrow(ax, 83, 51, 86, 51)
ax.text(93, 33, "під час запуску\nloader копіює\nпрограму в пам’ять", ha="center", va="top", fontsize=11)
save(fig, __file__)
