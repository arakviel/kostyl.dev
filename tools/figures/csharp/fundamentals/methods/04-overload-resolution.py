"""Вибір перевантаження (overloads.cs): які методи підходять і який кращий."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from matplotlib.patches import Rectangle  # noqa: E402

from _style import AMBER, BLUE, GREEN, GREY, INK, RED, canvas, save  # noqa: E402

MUTED = "#475569"
COLS = ["int", "long", "double", "string", "object"]
ROWS = [
    ("Print((byte)5)", {"int": 1, "long": 1, "double": 1, "object": 1}, "int"),
    ("Print(5L)", {"long": 1, "double": 1, "object": 1}, "long"),
    ("Print(5.0f)", {"double": 1, "object": 1}, "double"),
    ("Print(5m)", {"object": 1}, "object"),
    ("Print(null)", {"string": 1, "object": 1}, "string"),
]
fig, ax = canvas(15, 5.4)
ax.text(2, 94, "виклик", fontsize=13, fontweight="bold")
for j, c in enumerate(COLS):
    ax.text(31 + j * 12.5 + 5, 94, f"Print({c})", ha="center", fontsize=9.5, fontweight="bold",
            fontfamily="DejaVu Sans Mono")
ax.text(97, 94, "вибрано", ha="center", fontsize=12.5, fontweight="bold")
for r, (call, ok, best) in enumerate(ROWS):
    y = 76 - r * 15
    ax.text(2, y + 4, call, fontsize=12.5, fontfamily="DejaVu Sans Mono", va="center")
    for j, c in enumerate(COLS):
        x = 31 + j * 12.5
        fc = GREEN if c == best else (BLUE if c in ok else "white")
        ax.add_patch(Rectangle((x, y - 1), 10, 10, fc=fc, ec=INK if c in ok else "#CBD5E1", lw=1.3 if c in ok else 0.8))
        ax.text(x + 5, y + 4, "так" if c in ok else "—", ha="center", va="center", fontsize=11.5,
                color=INK if c in ok else "#94A3B8")
    ax.text(97, y + 4, best, ha="center", va="center", fontsize=12.5, fontfamily="DejaVu Sans Mono")
ax.text(2, -2, "«так» — аргумент неявно перетворюється на тип параметра; обирається найближче перетворення:\n"
              "int ближчий за long і double, double — єдиний числовий для float, object — крайній випадок (boxing).",
        fontsize=11.5, color=MUTED, linespacing=1.4)
ax.set_ylim(-12, 100)
save(fig, __file__)
