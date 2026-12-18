import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, arrow, box, canvas, save

fig, ax = canvas(12, 5.2)
ax.text(24, 97, "8086: сегмент і зміщення", ha="center", fontsize=15, fontweight="bold")
ax.text(77, 97, "x86-64: плоска модель", ha="center", fontsize=15, fontweight="bold")
ax.plot([50, 50], [4, 100], color="#CBD5E1", lw=1.2)

box(ax, 3, 76, 19, 11, "DS = 1234h\nсегмент", fc=BLUE, mono=False, size=12)
box(ax, 26, 76, 19, 11, "BX = 0010h\nзміщення", fc=GREEN, size=12)
arrow(ax, 12.5, 74, 20, 62)
arrow(ax, 35.5, 74, 28, 62)
box(ax, 5, 48, 38, 12, "1234h · 16 + 0010h", fc=GREY, mono=True, size=14)
arrow(ax, 24, 46, 24, 36)
box(ax, 11, 23, 26, 11, "12350h", fc=AMBER, mono=True, size=15)
ax.text(24, 12, "фізична адреса, 20 бітів\nодин сегмент охоплює 64 КіБ", ha="center", va="center", fontsize=12)

box(ax, 55, 76, 20, 11, "CS, DS, SS, ES\nбаза = 0", fc=GREY, size=12)
box(ax, 79, 76, 20, 11, "FS, GS\nбаза задана ОС", fc=AMBER, size=12)
arrow(ax, 65, 74, 72, 62)
box(ax, 57, 48, 40, 12, "адреса = зміщення з регістра", fc=GREEN, size=13)
arrow(ax, 77, 46, 77, 36)
box(ax, 57, 23, 40, 11, "один простір для коду,\nданих і стека", fc=BLUE, size=13)
ax.text(77, 12, "64-бітна віртуальна адреса,\nсегменти на неї не впливають", ha="center", va="center", fontsize=12)
save(fig, __file__)
