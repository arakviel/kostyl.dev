"""Формат RLE: пари (кількість, байт) і розбиття серій довших за 255."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(12, 4.6)


def cells(x, y, items, fc, w=7.0, h=11, size=12):
    for i, t in enumerate(items):
        box(ax, x + i * (w + 0.8), y, w, h, t, fc=fc[i] if isinstance(fc, list) else fc, mono=True, size=size)
    return x + len(items) * (w + 0.8)


ax.text(1, 94, "вхід  AAAB  (тест run of three and a single)", fontsize=12, va="center")
cells(2, 76, ["A", "A", "A", "B"], [BLUE, BLUE, BLUE, AMBER])
ax.text(37.5, 81.5, "→", fontsize=18, ha="center", va="center")
cells(42, 76, ["3", "A", "1", "B"], [BLUE, BLUE, AMBER, AMBER])
ax.text(42, 70, "пара: кількість, байт", fontsize=11, va="top")

ax.text(1, 56, "вхід  300 байтів 'A'  (тест 300 equal bytes)", fontsize=12, va="center")
box(ax, 2, 38, 28, 11, "A × 300", fc=BLUE, size=12)
ax.text(37.5, 43.5, "→", fontsize=18, ha="center", va="center")
cells(42, 38, ["255", "A", "45", "A"], [BLUE, BLUE, BLUE, BLUE], w=9)
ax.text(42, 32, "лічильник — один байт, тому серія\nдовша за 255 розбивається на дві пари", fontsize=11, va="top", linespacing=1.4)

ax.text(1, 12, "найгірший випадок  ABAB  →  1 A 1 B 1 A 1 B: вихід удвічі більший за вхід", fontsize=12, va="center")
save(fig, __file__)
