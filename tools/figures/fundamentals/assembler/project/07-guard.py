"""Сторожові байти навколо вихідного буфера. Значення — з запуску repro overrun."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(12, 4.6)
w = 6.2


def row(y, label, data, guard, bad=()):
    ax.text(1, y + 6, label, fontsize=12, va="center")
    x = 3
    box(ax, x, y - 6, w + 1.8, 9, "CD ...", fc=GREY, mono=True, size=10.5)
    x += w + 3.0
    for i, v in enumerate(data):
        box(ax, x, y - 6, w, 9, v, fc=BLUE, mono=True, size=12)
        x += w + 0.8
    x += 1.2
    for i, v in enumerate(guard):
        box(ax, x, y - 6, w, 9, v, fc=RED if i in bad else GREY, mono=True, size=12, lw=2.0 if i in bad else 1.4)
        x += w + 0.8
    return x


ax.text(3 + 3.5, 96, "сторожові\nбайти до", ha="center", va="center", fontsize=10.5)
ax.text(3 + w + 3.0 + 2 * (w + 0.8), 96, "буфер: 4 байти", ha="center", va="center", fontsize=11)
ax.text(3 + w + 3.0 + 4 * (w + 0.8) + 1.2 + 2 * (w + 0.8), 96, "сторожові байти після", ha="center", va="center", fontsize=11)
row(76, "rle.asm з перевіркою місткості: результат -1", ["02", "41", "02", "42"], ["CD", "CD", "CD", "CD"])
row(46, "rle без перевірки: результат 6, два байти за межами", ["02", "41", "02", "42"], ["02", "43", "CD", "CD"], bad=(0, 1))
ax.text(1, 18, "третя пара (2, 'C') не вміщується в буфер: її байти 02 43 потрапили в сторожові", fontsize=11.5, va="center")
save(fig, __file__)
