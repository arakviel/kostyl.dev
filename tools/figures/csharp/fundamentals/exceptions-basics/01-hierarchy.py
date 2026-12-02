"""Ієрархія стандартних винятків (за вивідом samples/csharp/fundamentals/17-exceptions/hierarchy.cs)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(13, 9.4)
ROW = 5.55
rows = [  # (рівень, назва, колір)
    (2, "ArithmeticException", BLUE), (3, "DivideByZeroException", GREEN), (3, "OverflowException", GREEN),
    (2, "ArgumentException", BLUE), (3, "ArgumentNullException", GREEN), (3, "ArgumentOutOfRangeException", GREEN),
    (2, "IOException", BLUE), (3, "FileNotFoundException", GREEN),
    (2, "FormatException", GREEN), (2, "InvalidCastException", GREEN), (2, "NullReferenceException", GREEN),
    (2, "IndexOutOfRangeException", GREEN), (2, "InvalidOperationException", GREEN),
    (2, "KeyNotFoundException", GREEN), (2, "NotSupportedException", GREEN), (2, "NotImplementedException", GREEN),
]
X = {2: 40, 3: 72}
W = {2: 29, 3: 27}
top = 96
ys = []
for i, (level, name, color) in enumerate(rows):
    y = top - i * ROW
    ys.append(y)
    box(ax, X[level], y - 2, W[level], 4.2, name, fc=color, size=11, mono=True)
mid = (ys[0] + ys[-1]) / 2
box(ax, 1, mid - 2.5, 14, 5, "Exception", fc=RED, size=12.5, mono=True, weight="bold")
box(ax, 19, mid - 2.5, 16.5, 5, "SystemException", fc=AMBER, size=11.5, mono=True)
arrow(ax, 15.6, mid, 18.6, mid)
# лінії від SystemException до рівня 2
ax.plot([37.5, 37.5], [ys[0], ys[-1]], color="#475569", lw=1.4)
ax.plot([35.5, 37.5], [mid, mid], color="#475569", lw=1.4)
for (level, _, _), y in zip(rows, ys):
    if level == 2:
        ax.plot([37.5, 39.8], [y, y], color="#475569", lw=1.4)
# лінії рівня 3
parent_y = None
for (level, _, _), y in zip(rows, ys):
    if level == 2:
        parent_y = y
    else:
        ax.plot([69.5, 69.5], [parent_y - 2, y], color="#475569", lw=1.2)
        ax.plot([69.5, 71.8], [y, y], color="#475569", lw=1.2)
ax.text(1, 3, "Ліворуч — спільні базові типи, праворуч — що від них успадковано. Усі винятки зрештою успадковують Exception.",
        fontsize=11, color="#475569")
save(fig, __file__)
