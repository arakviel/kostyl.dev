"""idiv та div: ділене в RDX:RAX, частка в RAX, остача в RDX."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, arrow, box, canvas, plt, save

fig, ax = canvas(10, 3.8)
ax.text(20, 92, "ділене — 128 бітів", ha="center", va="center", fontsize=12, fontweight="bold")
box(ax, 2, 62, 17, 20, "RDX\nстарші", fc=BLUE, size=12)
box(ax, 21, 62, 17, 20, "RAX\nмолодші", fc=BLUE, size=12)
box(ax, 9, 16, 22, 20, "дільник: регістр\nабо пам'ять", fc=GREY, size=12)
box(ax, 45, 39, 13, 20, "idiv\ndiv", fc=AMBER, size=14, mono=True)
arrow(ax, 39, 70, 44.4, 57)
arrow(ax, 32, 27, 44.4, 43)
box(ax, 70, 62, 28, 20, "RAX = частка", fc=GREEN, size=13)
box(ax, 70, 16, 28, 20, "RDX = остача", fc=GREEN, size=13)
arrow(ax, 59, 54, 69, 70)
arrow(ax, 59, 44, 69, 28)
ax.text(50, 3, "-17 / 5:  частка -3, остача -2  (знак остачі такий, як у діленого)", ha="center", va="center", fontsize=12)
save(fig, __file__)
plt.close(fig)
