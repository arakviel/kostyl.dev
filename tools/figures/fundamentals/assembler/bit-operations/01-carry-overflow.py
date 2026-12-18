"""CF і OF на байтах: додавання у стовпчик (значення з прикладу flags8)."""
from _grid import *  # noqa: F403


def column(ax, x0, a, b, title, lines):
    s = a + b
    carries = [((a & ((1 << i) - 1)) + (b & ((1 << i) - 1))) >> i for i in range(9)]
    text(ax, x0 + 5.2, 9.3, title, size=16, ha="center", weight="bold")
    xs = [x0 + 1.0 + i + 0.4 * (i // 4) for i in range(8)]
    text(ax, x0 - 0.1, 8.25, "перенесення", size=10.5, color=MUTED)
    for i, cx in enumerate(xs):          # перенесення у розряд 7..1
        bit = 7 - i
        if carries[bit]:
            text(ax, cx + 0.5, 7.6, "1", size=13, ha="center", color=RED_INK, mono=True)
    bits(ax, x0 + 1.0, 6.2, a)
    bits(ax, x0 + 1.0, 5.0, b)
    text(ax, x0 + 0.45, 5.5, "+", size=20, ha="center")
    ax.plot([x0 + 0.1, x0 + 9.6], [4.65, 4.65], color=INK, lw=1.8)
    bits(ax, x0 + 1.0, 3.2, s & 0xFF, fills=[BLUE] * 8)
    if s > 255:
        cell(ax, x0 - 0.25, 3.2, "1", fc=RED, color=RED_INK, weight="bold")
    for k, (line, color) in enumerate(lines):
        text(ax, x0 + 0.1, 2.3 - 0.75 * k, line, size=13, color=color)


fig, ax = grid(24, 10, 0.52)
column(ax, 0.8, 200, 100, "200 + 100 = 2C (44)", [
    ("перенесення за старший біт: CF = 1", RED_INK),
    ("без знака: 200 + 100 = 44 — неправильно", INK),
    ("зі знаком: −56 + 100 = 44 — правильно, OF = 0", INK),
])
column(ax, 13.6, 100, 100, "100 + 100 = C8 (200 або −56)", [
    ("за старший біт нічого не вийшло: CF = 0", INK),
    ("без знака: 100 + 100 = 200 — правильно", INK),
    ("зі знаком: 100 + 100 = −56 — неправильно, OF = 1", RED_INK),
])
ax.plot([12.2, 12.2], [0.4, 9.6], color=GREY, lw=2)
save(fig, __file__)
