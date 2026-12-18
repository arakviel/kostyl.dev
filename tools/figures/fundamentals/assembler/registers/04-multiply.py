"""mul та imul з одним операндом: 128-бітний добуток у парі RDX:RAX."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, arrow, box, canvas, plt, save

fig, ax = canvas(10, 3.6)
box(ax, 2, 66, 26, 20, "RAX\nперший множник", fc=GREEN, size=12)
box(ax, 2, 20, 26, 20, "операнд\n(регістр або пам'ять)", fc=GREY, size=12)
box(ax, 36, 43, 14, 20, "mul\nimul", fc=AMBER, size=14, mono=True)
arrow(ax, 29, 74, 35.4, 60)
arrow(ax, 29, 32, 35.4, 46)
box(ax, 60, 43, 18, 20, "RDX\nстарші 64 біти", fc=BLUE, size=11)
box(ax, 80, 43, 18, 20, "RAX\nмолодші 64 біти", fc=BLUE, size=11)
arrow(ax, 51, 53, 58.6, 53)
ax.text(79, 74, "добуток — 128 бітів", ha="center", va="center", fontsize=12, fontweight="bold")
ax.text(79, 28, "попередні значення RDX і RAX втрачаються", ha="center", va="center", fontsize=11)
save(fig, __file__)
plt.close(fig)
