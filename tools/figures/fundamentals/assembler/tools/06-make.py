"""Залежності Makefile проєкту: що перебудовується після зміни одного файлу."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[5] / "tools/figures"))
from _style import *  # noqa: F401,F403
from _style import AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save

fig, ax = canvas(13, 5.2)
ax.text(50, 96, "Після touch nasm/sum.asm make виконує лише два рядки", ha="center", fontsize=14, weight="bold")
srcs = [("app.cpp", 74, GREY), ("nasm/sum.asm", 44, AMBER), ("nasm/mean.asm", 14, GREY)]
objs = [("build/app.o", 74, GREY), ("build/sum.o", 44, AMBER), ("build/mean.o", 14, GREY)]
for (s, y, c), (o, _, c2) in zip(srcs, objs):
    box(ax, 2, y, 22, 14, s, fc=c, mono=True, size=11)
    box(ax, 38, y, 22, 14, o, fc=c2, mono=True, size=11)
    arrow(ax, 25, y + 7, 37, y + 7)
    arrow(ax, 61, y + 7, 73, 47 + (y - 44) * 0.12)
box(ax, 74, 40, 24, 14, "build/app", fc=BLUE, mono=True, size=11)
ax.text(31, 88, "g++ -c   /   nasm", ha="center", fontsize=10.5)
ax.text(86, 30, "g++ ... -o build/app", ha="center", fontsize=10.5)
ax.text(2, 2, "Жовтий: файл змінено. nasm створює новий sum.o, g++ збирає новий app. app.o і mean.o лишаються як були.", fontsize=10.5)
save(fig, __file__)
