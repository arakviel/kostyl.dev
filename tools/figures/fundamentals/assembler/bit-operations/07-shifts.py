"""shl, shr, sar на байті 1011 0101 (зсув на 1 позицію)."""
from _grid import *  # noqa: F403

v = 0b10110101
fig, ax = grid(36, 16.6, 0.4)


def panel(y, title, result, kind):
    text(ax, 0.3, y + 3.4, title, size=16, weight="bold")
    top = bits(ax, 9.0, y + 2.6, v, size=15)
    fills = ["white"] * 8
    if kind == "shl":
        fills[7] = AMBER
    else:
        fills[0] = AMBER
    bot = bits(ax, 9.0, y + 0.2, result, size=15, fills=fills)
    step = -1 if kind == "shl" else 1
    for i in range(8):
        j = i + step
        if 0 <= j < 8:
            arrow(ax, (top[i], y + 2.55), (bot[j], y + 1.25), color="#94A3B8", lw=1.1)
    if kind == "shl":
        cell(ax, 5.6, y + 0.2, "1", fc=RED, color=RED_INK, weight="bold")
        text(ax, 6.1, y - 0.25, "CF", size=12, ha="center", color=RED_INK)
        arrow(ax, (top[0], y + 2.55), (6.4, y + 1.25), color=RED_INK)
        cell(ax, 21.0, y + 0.2, "0", fc=AMBER)
        arrow(ax, (20.95, y + 0.7), (18.55, y + 0.7), color="#B45309")
        note = "справа заходить 0\nодин крок = множення на 2\n1011 0101 → 0110 1010"
    else:
        cell(ax, 21.0, y + 0.2, "1", fc=RED, color=RED_INK, weight="bold")
        text(ax, 21.5, y - 0.25, "CF", size=12, ha="center", color=RED_INK)
        arrow(ax, (top[7], y + 2.55), (21.5, y + 1.25), color=RED_INK)
        if kind == "shr":
            cell(ax, 5.6, y + 0.2, "0", fc=AMBER)
            arrow(ax, (6.7, y + 0.7), (8.95, y + 0.7), color="#B45309")
            note = "зліва заходить 0\nділення на 2 без знака\n181 → 90"
        else:
            arrow(ax, (top[0], y + 2.55), (bot[0], y + 1.25), color="#B45309", lw=2)
            note = "знаковий біт лишається\nділення на 2 зі знаком\n−75 → −38"
    text(ax, 23.3, y + 1.9, note, size=13)


panel(12.0, "shl al, 1", (v << 1) & 0xFF, "shl")
panel(6.4, "shr al, 1", v >> 1, "shr")
panel(0.8, "sar al, 1", (v >> 1) | 0x80, "sar")
save(fig, __file__)
