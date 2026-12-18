"""rol, ror, rcl, rcr на байті 1011 0101 (CF перед rcl і rcr дорівнює 0)."""
from _grid import *  # noqa: F403

v = 0b10110101
fig, ax = grid(33, 16.4, 0.4)


def panel(y, title, result, cf, path, note):
    text(ax, 0.3, y + 1.0, title, size=16, weight="bold", mono=True)
    xs = bits(ax, 7.0, y + 0.5, result, size=15)
    left, right = xs[0] - 0.5, xs[-1] + 0.5
    cfx = {"rol": 4.0, "rcl": 4.0, "ror": 17.0, "rcr": 17.0}[title[:3]]
    cell(ax, cfx, y + 0.5, str(cf), fc=RED, color=RED_INK, weight="bold")
    text(ax, cfx + 0.5, y + 0.05, "CF", size=12, ha="center", color=RED_INK)
    top, low = y + 1.55, y + 2.5

    def line(points):
        px, py = zip(*points)
        ax.plot(px[:-1], py[:-1], color=BLUE_INK, lw=1.8)
        arrow(ax, points[-2], points[-1], color=BLUE_INK, lw=1.8)

    mid = y + 1.0
    if path == "rol":      # старший біт -> молодший і копія в CF
        line([(xs[0], top), (xs[0], low), (xs[-1], low), (xs[-1], top)])
        arrow(ax, (left, mid), (cfx + 1.05, mid), color=RED_INK)
    elif path == "ror":
        line([(xs[-1], top), (xs[-1], low), (xs[0], low), (xs[0], top)])
        arrow(ax, (right, mid), (cfx - 0.05, mid), color=RED_INK)
    elif path == "rcl":    # старший біт -> CF -> молодший
        arrow(ax, (left, mid), (cfx + 1.05, mid), color=BLUE_INK, lw=1.8)
        line([(cfx + 0.5, top), (cfx + 0.5, low), (xs[-1], low), (xs[-1], top)])
    else:
        arrow(ax, (right, mid), (cfx - 0.05, mid), color=BLUE_INK, lw=1.8)
        line([(cfx + 0.5, top), (cfx + 0.5, low), (xs[0], low), (xs[0], top)])
    text(ax, 19.3, y + 1.2, note, size=13)


panel(12.4, "rol al, 1", 0x6B, 1, "rol", "старший біт переходить у молодший\n8 бітів по колу, копія в CF")
panel(8.4, "ror al, 1", 0xDA, 1, "ror", "молодший біт переходить у старший\n8 бітів по колу, копія в CF")
panel(4.4, "rcl al, 1", 0x6A, 1, "rcl", "коло з 9 бітів: CF — одна з ланок\nу молодший біт іде старий CF = 0")
panel(0.4, "rcr al, 1", 0x5A, 1, "rcr", "коло з 9 бітів у зворотний бік\nу старший біт іде старий CF = 0")
save(fig, __file__)
