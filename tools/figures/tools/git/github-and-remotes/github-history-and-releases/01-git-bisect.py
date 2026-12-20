"""Порівняння бінарного пошуку git bisect на 8 комітах."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import AMBER, BLUE, GREEN, INK, RED, arrow, box, canvas, save

fig, ax = canvas(11.5, 3.3)
ax.text(50, 92, "Як git bisect знаходить зламаний коміт за 3 кроки замість 8", ha="center", fontsize=14, fontweight="bold", color=INK)

xs = [8, 20, 32, 44, 56, 68, 80, 92]
labels = ["c1\ngood", "c2", "c3", "c4\nкрок 1", "c5", "c6\nкрок 2", "c7", "c8\nbad"]
colors = [GREEN, "#E2E8F0", "#E2E8F0", AMBER, "#E2E8F0", RED, "#E2E8F0", RED]
for i, (x, lbl, fc) in enumerate(zip(xs, labels, colors)):
    box(ax, x - 4.8, 38, 9.6, 30, lbl, fc=fc, size=9.8)
    if i > 0:
        arrow(ax, xs[i - 1] + 5.1, 53, x - 5.1, 53, lw=1.2)

ax.text(50, 18, "Крок 1: перевірка середини (c4) -> good.  Крок 2: середина правої половини (c6) -> bad.\n"
                "Крок 3: перевірка c5 -> good  =>  винний коміт c6 знайдено за O(log N).",
        ha="center", va="center", fontsize=10.2, color=INK)
save(fig, __file__)
