"""Стек на вході у функцію з вісьмома параметрами."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, INK, RED, box, canvas, save  # noqa: E402

fig, ax = canvas(12, 5.6)


def column(x, title, rows):
    ax.text(x + 17, 97, title, ha="center", fontsize=14, weight="bold")
    top = 88
    h = 8.5
    for i, (addr, text, color) in enumerate(rows):
        y = top - (i + 1) * (h + 0.8)
        box(ax, x, y, 36, h, text, fc=color, size=12)
        ax.text(x - 1.5, y + h / 2, addr, ha="right", va="center", fontsize=12, fontfamily="DejaVu Sans Mono")


win = [("+64", "a8", AMBER), ("+56", "a7", AMBER), ("+48", "a6", AMBER), ("+40", "a5", AMBER),
       ("+32", "тіньовий простір: місце для R9", GREY), ("+24", "тіньовий простір: місце для R8", GREY),
       ("+16", "тіньовий простір: місце для RDX", GREY), ("+8", "тіньовий простір: місце для RCX", GREY),
       ("+0", "адреса повернення", RED)]
lin = [("+16", "a8", AMBER), ("+8", "a7", AMBER), ("+0", "адреса повернення", RED)]
column(10, "Windows x64: 9 слів від RSP", win)
column(62, "System V: 3 слова від RSP", lin)
ax.text(62 + 17, 50, "Тіньового простору немає:\nпараметри 7 і 8 одразу\nпісля адреси повернення", ha="center", va="top", fontsize=12.5)
save(fig, __file__)
