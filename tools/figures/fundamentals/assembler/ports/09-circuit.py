import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import BLUE, GREEN, canvas, plt, save  # noqa: E402

fig, ax = canvas(11, 5.2)
INK = "#1E293B"


def wire(*points, color=INK):
    ax.plot([p[0] for p in points], [p[1] for p in points], color=color, lw=2)


def ground(x, y):
    for i, half in enumerate((3.2, 2.1, 1.0)):
        wire((x - half, y - i * 2.2), (x + half, y - i * 2.2))
    ax.text(x, y - 9, "GND", ha="center", va="center", fontsize=12)


ax.add_patch(plt.Rectangle((4, 6), 26, 82, fc=BLUE, ec=INK, lw=1.5))
ax.text(17, 93, "ATmega328P", ha="center", fontsize=14, fontweight="bold")
ax.text(28, 70, "PB5  (13)", ha="right", va="center", fontsize=13, family="DejaVu Sans Mono")
ax.text(28, 28, "PD2  (2)", ha="right", va="center", fontsize=13, family="DejaVu Sans Mono")

# світлодіод з резистором
wire((30, 70), (42, 70))
ax.add_patch(plt.Rectangle((42, 66), 14, 8, fc="white", ec=INK, lw=2))
ax.text(49, 79, "резистор 220 Ом", ha="center", fontsize=12.5)
wire((56, 70), (66, 70))
ax.add_patch(plt.Polygon([[66, 76], [66, 64], [74, 70]], closed=True, fc=GREEN, ec=INK, lw=2))
wire((74, 76), (74, 64))
ax.text(70, 84, "світлодіод", ha="center", fontsize=12.5)
ax.text(64, 62, "+", ha="center", fontsize=15)
ax.text(77, 62, "−", ha="center", fontsize=15)
wire((74, 70), (88, 70), (88, 64))
ground(88, 64)

# кнопка на землю
wire((30, 28), (52, 28))
ax.plot(52, 28, "o", color=INK, ms=7)
ax.plot(66, 28, "o", color=INK, ms=7)
wire((52, 34), (66, 34))
wire((59, 34), (59, 40))
ax.text(59, 44, "кнопка (розімкнена)", ha="center", fontsize=12.5)
wire((66, 28), (88, 28), (88, 22))
ground(88, 22)
ax.text(41, 19, "всередині чипа\nпідтяжка до 5 В", ha="center", va="center", fontsize=12)

save(fig, __file__)
