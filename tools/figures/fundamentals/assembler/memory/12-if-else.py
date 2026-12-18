import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, RED, arrow, box, canvas, save

fig, ax = canvas(11.5, 6)
ax.text(19, 97, "C#", ha="center", fontsize=14, fontweight="bold")
ax.text(70, 97, "асемблер", ha="center", fontsize=14, fontweight="bold")
box(ax, 2, 42, 35, 46, "if (km <= limit)\n{\n    then-гілка\n}\nelse\n{\n    else-гілка\n}", fc=GREY, mono=True,
    size=13.5, align="left")

box(ax, 50, 81, 40, 10, "cmp rcx, rdx\njg long_trip", fc=AMBER, mono=True, size=13)
box(ax, 50, 59, 40, 11, "then-гілка\njmp done", fc=BLUE, mono=True, size=13)
box(ax, 50, 35, 40, 11, "long_trip:\nelse-гілка", fc=GREEN, mono=True, size=13)
box(ax, 50, 13, 40, 9, "done:\nret", fc=GREY, mono=True, size=13)
arrow(ax, 70, 79.5, 70, 71.5)
ax.text(72, 75.5, "km <= limit: далі", fontsize=11.5, va="center")
arrow(ax, 70, 57.5, 70, 47.5, ls="--", color="#94A3B8")
ax.text(72, 52.5, "сюди не потрапляємо", fontsize=11.5, va="center", color="#64748B")
arrow(ax, 70, 33.5, 70, 23.5)
arrow(ax, 91, 86, 91, 41, rad=-0.75, color="#DC2626")
ax.text(114, 63, "jg:\nkm > limit", fontsize=11.5, ha="center", color="#DC2626")
arrow(ax, 49, 62, 49, 19, rad=0.3, color="#2563EB")
ax.text(40.5, 27, "jmp done", fontsize=12, ha="center", color="#2563EB", fontfamily="DejaVu Sans Mono")
save(fig, __file__)
