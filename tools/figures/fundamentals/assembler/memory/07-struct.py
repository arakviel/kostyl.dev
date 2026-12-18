import sys
from pathlib import Path

from matplotlib.patches import Rectangle

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, INK, RED, canvas, save

fig, ax = canvas(13, 4.2)
W = 3.6
X = 8


def layout(y, parts, title):
    ax.text(X, y + 18, title, fontsize=13.5, fontweight="bold")
    for start, size, text, color in parts:
        ax.add_patch(Rectangle((X + start * W, y), size * W, 11, fc=color, ec=INK, lw=1.3,
                               hatch="///" if color == "#FFFFFF" else None))
        ax.text(X + (start + size / 2) * W, y + 5.5, text, ha="center", va="center", fontsize=11.5,
                bbox=dict(fc="white", ec="none", pad=1.5) if color == "#FFFFFF" else None)
    for start in sorted({p[0] for p in parts} | {parts[-1][0] + parts[-1][1]}):
        ax.text(X + start * W, y - 6, str(start), ha="center", fontsize=11.5, fontfamily="DejaVu Sans Mono")


layout(68, [(0, 1, "1", BLUE), (1, 3, "3", "#FFFFFF"), (4, 4, "age", GREEN), (8, 8, "points", AMBER),
            (16, 2, "year", RED), (18, 6, "6 порожніх", "#FFFFFF")],
       "Як у C++ (STRUCT 8): поле за адресою, кратною розміру, разом 24 байти")
layout(20, [(0, 1, "1", BLUE), (1, 4, "age", GREEN), (5, 8, "points", AMBER), (13, 2, "year", RED)],
       "Щільно (STRUCT без числа, struc без alignb): 15 байтів, інші зміщення")
ax.text(X, 2, "Синя клітинка — поле letter (1 байт). Штриховані байти не використовуються.", fontsize=12)
save(fig, __file__)
