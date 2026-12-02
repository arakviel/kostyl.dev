"""b = a — одне посилання на один об'єкт; new — окремий об'єкт."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, RED, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(13, 5.4)
ax.text(2, 95, "Point b = a;", fontsize=15, fontfamily="DejaVu Sans Mono", fontweight="bold")
ax.text(54, 95, "Point c = new Point();", fontsize=15, fontfamily="DejaVu Sans Mono", fontweight="bold")
box(ax, 2, 62, 14, 12, "a", fc=BLUE, mono=True, size=14)
box(ax, 2, 36, 14, 12, "b", fc=BLUE, mono=True, size=14)
box(ax, 30, 40, 20, 28, "x = 100\ny = 2", fc=GREEN, mono=True, size=13)
arrow(ax, 16.8, 68, 29.5, 58)
arrow(ax, 16.8, 42, 29.5, 50)
ax.text(30, 30, "один об'єкт, два імені", fontsize=12, color="#15803D")
box(ax, 54, 62, 14, 12, "a", fc=BLUE, mono=True, size=14)
box(ax, 54, 36, 14, 12, "c", fc=BLUE, mono=True, size=14)
box(ax, 78, 62, 20, 16, "x = 100\ny = 2", fc=GREEN, mono=True, size=12)
box(ax, 78, 32, 20, 16, "x = 100\ny = 2", fc=AMBER, mono=True, size=12)
arrow(ax, 68.8, 68, 77.5, 70)
arrow(ax, 68.8, 42, 77.5, 40)
ax.text(54, 22, "два об'єкти з однаковими даними", fontsize=12, color="#B45309")
ax.text(54, 14, "a == c: False  (різні об'єкти)", fontsize=12, fontfamily="DejaVu Sans Mono")
ax.text(2, 14, "a == b: True", fontsize=12, fontfamily="DejaVu Sans Mono")
save(fig, __file__)
