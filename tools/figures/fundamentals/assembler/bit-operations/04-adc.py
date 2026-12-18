"""128-бітне додавання двома 64-бітними інструкціями (значення з прикладу wide)."""
from _grid import *  # noqa: F403

fig, ax = grid(27, 9.4, 0.46)
hi_x, lo_x, w = 5.0, 16.4, 9.8
text(ax, hi_x + w / 2, 8.8, "старша половина (біти 64–127)", size=14, ha="center", weight="bold")
text(ax, lo_x + w / 2, 8.8, "молодша половина (біти 0–63)", size=14, ha="center", weight="bold")
rows = [(6.9, "a", "0000000000000000", "FFFFFFFFFFFFFFFF"), (5.4, "b", "0000000000000000", "0000000000000001")]
for y, name, hi, lo in rows:
    text(ax, 2.0, y + 0.55, name, size=17, ha="center", mono=True)
    cell(ax, hi_x, y, hi, w=w, h=1.1, size=15)
    cell(ax, lo_x, y, lo, w=w, h=1.1, size=15)
ax.plot([1.2, 26.4], [4.9, 4.9], color=INK, lw=1.8)
text(ax, 2.0, 3.35, "a + b", size=17, ha="center", mono=True)
cell(ax, hi_x, 2.8, "0000000000000001", fc=GREEN, w=w, h=1.1, size=15)
cell(ax, lo_x, 2.8, "0000000000000000", fc=BLUE, w=w, h=1.1, size=15)
cell(ax, 14.9, 0.6, "CF = 1", fc=RED, w=2.4, h=1.0, size=13, color=RED_INK, weight="bold")
arrow(ax, (lo_x + 1.6, 2.75), (17.3, 1.2), color=RED_INK, rad=-0.25)
arrow(ax, (14.85, 1.1), (hi_x + w - 1.0, 2.75), color=RED_INK, rad=-0.25)
text(ax, lo_x + w / 2 + 1.0, 1.9, "add: спочатку молодші", size=13, ha="center", color=BLUE_INK)
text(ax, hi_x + w / 2 - 1.5, 1.9, "adc: потім старші + CF", size=13, ha="center", color=GREEN_INK)
save(fig, __file__)
