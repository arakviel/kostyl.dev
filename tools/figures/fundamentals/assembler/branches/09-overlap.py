"""Перекриття блоків: копіювання вперед і назад. Значення з запуску smear та shift."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import *  # noqa: E402,F403

fig, ax = canvas(11.5, 5.2)


def row(y, values, colors):
    for i, (v, c) in enumerate(zip(values, colors)):
        box(ax, 36 + i * 12, y, 10.5, 12, v, fc=c, mono=True, size=14)


ax.text(2, 88, "було", fontsize=13.5, va="center")
row(82, ["10", "20", "30", "40", "0"], [BLUE] * 4 + [GREY])
ax.text(2, 52, "уперед (DF = 0):\nrep movsq", fontsize=13.5, va="center")
row(46, ["10", "10", "10", "10", "10"], [GREY] + [RED] * 4)
ax.text(2, 16, "назад (DF = 1):\nstd + rep movsq", fontsize=13.5, va="center")
row(10, ["10", "10", "20", "30", "40"], [GREY] + [GREEN] * 4)
arrow(ax, 41, 75, 53, 61, color="#DC2626")
ax.text(68, 70, "копія 10 стає\nджерелом наступного кроку", fontsize=12, va="center")
save(fig, __file__)
