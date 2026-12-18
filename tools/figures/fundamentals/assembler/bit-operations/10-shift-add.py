"""13 * 11 зсувами та додаванням — множення у стовпчик у двійковій системі."""
from _grid import *  # noqa: F403

fig, ax = grid(34, 12.4, 0.42)
text(ax, 0.3, 11.6, "крок", size=13, weight="bold")
text(ax, 3.2, 11.6, "біт множника 11 = 1011", size=13, weight="bold")
text(ax, 13.6, 11.6, "множене 13, зсунуте ліворуч", size=13, weight="bold")
text(ax, 27.0, 11.6, "добуток", size=13, weight="bold")
rows = [(1, "біт 0 = 1", 13, True, 13), (2, "біт 1 = 1", 26, True, 39),
        (3, "біт 2 = 0", 52, False, 39), (4, "біт 3 = 1", 104, True, 143)]
for k, (n, bit, val, add, total) in enumerate(rows):
    y = 9.6 - k * 2.0
    text(ax, 0.9, y + 0.5, str(n), size=15, mono=True)
    text(ax, 3.2, y + 0.5, bit + (" → додати" if add else " → пропустити"), size=14)
    bits(ax, 13.6, y, val, size=14, fills=[GREEN if add and (val >> (7 - i) & 1) else "white" for i in range(8)])
    text(ax, 23.2, y + 0.5, f"= {val}", size=13, mono=True, color=INK if add else MUTED)
    text(ax, 27.0, y + 0.5, str(total), size=17, mono=True, weight="bold")
ax.plot([0.3, 33.5], [2.9, 2.9], color=INK, lw=1.6)
text(ax, 0.3, 1.8, "13 + 26 + 104 = 143 = 13 · 11", size=15, weight="bold")
text(ax, 0.3, 0.7, "Повторів стільки, скільки бітів у множнику (4), а не скільки його значення (11).", size=13)
save(fig, __file__)
