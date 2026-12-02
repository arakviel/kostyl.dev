"""Як Dictionary знаходить значення: hash -> bucket -> entry."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(13, 5.6)
box(ax, 1, 60, 17, 16, 'ключ\n"сливи"', fc=BLUE, size=12.5, mono=True)
box(ax, 24, 60, 17, 16, "GetHashCode()\n= 917 304", fc=AMBER, size=11.5, mono=True)
box(ax, 47, 60, 17, 16, "917 304 % 5\n= bucket 4", fc=AMBER, size=11.5, mono=True)
arrow(ax, 18.6, 68, 23.6, 68)
arrow(ax, 41.6, 68, 46.6, 68)
for i, v in enumerate(["-1", "0", "-1", "-1", "2"]):
    box(ax, 70 + i * 5.8, 74, 5.2, 11, v, fc=GREEN if i == 4 else GREY, size=11, mono=True)
    ax.text(72.6 + i * 5.8, 70, str(i), ha="center", fontsize=9.5, color="#475569")
ax.text(70, 90, "buckets: int[5]", fontsize=12, fontfamily="DejaVu Sans Mono")
arrow(ax, 64.6, 68, 69.6, 79)
ax.text(1, 50, "entries (масив записів)", fontsize=12, fontfamily="DejaVu Sans Mono")
rows = [("яблука", "15"), ("груші", "7"), ("сливи", "20")]
for i, (k, v) in enumerate(rows):
    fc = GREEN if k == "сливи" else GREY
    box(ax, 1 + i * 26, 28, 24, 14, f"[{i}] {k}: {v}", fc=fc, size=11.5, mono=True)
arrow(ax, 96, 74, 60, 42)
ax.text(80, 52, "у bucket 4 лежить номер запису: 2", fontsize=11, color="#475569")
ax.text(1, 6, "Пошук: порахувати хеш ключа, вибрати bucket, перейти до запису й порівняти ключ через Equals.\nЧас майже не залежить від кількості елементів. Числа умовні, схема спрощена.",
        fontsize=12, color="#334155", linespacing=1.5)
save(fig, __file__)
