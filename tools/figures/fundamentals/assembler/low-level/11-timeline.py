import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import BLUE, GREEN, GREY, INK, Rectangle, canvas, save  # noqa: E402

fig, ax = canvas(12, 4.4)
ax.text(1, 96, "Співпрограми передають процесор одна одній", fontsize=14, fontweight="bold", va="center")
lanes = [(66, "планувальник", GREY), (38, "співпрограма A", BLUE), (10, "співпрограма B", GREEN)]
for y, name, _ in lanes:
    ax.text(1, y + 8, name, fontsize=11.5, va="center", fontweight="bold")
    ax.plot([21, 99], [y + 8, y + 8], color="#CBD5E1", lw=1)
# (смуга, початок, кінець, підпис)
runs = [(0, 21, 26, ""), (1, 26, 36, "A: step 1"), (0, 36, 40, ""), (2, 40, 50, "B: step 1"), (0, 50, 54, ""),
        (1, 54, 64, "A: step 2"), (0, 64, 68, ""), (2, 68, 78, "B: step 2"), (0, 78, 82, ""), (1, 82, 92, "A: step 3"), (0, 92, 96, "")]
for lane, x1, x2, text in runs:
    y, _, color = lanes[lane]
    ax.add_patch(Rectangle((x1, y + 2), x2 - x1, 12, fc=color, ec=INK, lw=1.3, zorder=3))
    if text:
        ax.text((x1 + x2) / 2, y + 8, text, ha="center", va="center", fontsize=10.5, fontfamily="DejaVu Sans Mono", zorder=4)
for x in (26, 36, 40, 50, 54, 64, 68, 78, 82, 92):
    ax.plot([x, x], [4, 80], color="#94A3B8", lw=0.9, ls=":", zorder=1)
ax.text(60, -4, "кожна вертикальна межа — виклик switch_context", ha="center", fontsize=11.5)
save(fig, __file__)
