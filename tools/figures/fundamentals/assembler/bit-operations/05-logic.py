"""and, or, xor, not по бітах (значення з прикладу logic)."""
from _grid import *  # noqa: F403

a, b = 0b10101100, 0b00001111
fig, ax = grid(46, 7.6, 0.34)
for k, (title, value, rule) in enumerate((
        ("and", a & b, "1, якщо 1 в обох"), ("or", a | b, "1, якщо 1 хоч в одному"),
        ("xor", a ^ b, "1, якщо біти різні"), ("not", ~a & 0xFF, "кожен біт навпаки"))):
    x = 0.6 + k * 11.6
    text(ax, x + 5.3, 7.0, title, size=17, ha="center", weight="bold", mono=True)
    bits(ax, x + 1.0, 4.9, a, size=13)
    if title != "not":
        bits(ax, x + 1.0, 3.6, b, size=13)
    text(ax, x + 0.3, 5.4, "a", size=13, ha="center", mono=True)
    if title != "not":
        text(ax, x + 0.3, 4.1, "b", size=13, ha="center", mono=True)
    ax.plot([x, x + 10.4], [3.25, 3.25], color=INK, lw=1.6)
    bits(ax, x + 1.0, 1.9, value, size=13, fills=[GREEN if value >> (7 - i) & 1 else "white" for i in range(8)])
    text(ax, x + 5.3, 0.8, rule, size=12.5, ha="center")
save(fig, __file__)
