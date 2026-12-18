import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import *  # noqa: E402,F403

fig, ax = canvas(12, 4.6)
ax.text(10, 95, "Виклик у C++", ha="center", fontsize=13, fontweight="bold")
ax.text(44, 95, "Windows (MASM)", ha="center", fontsize=13, fontweight="bold")
ax.text(70, 95, "Linux (NASM)", ha="center", fontsize=13, fontweight="bold")
box(ax, 1, 44, 19, 14, "calc(a, b, c)", fc=GREY, mono=True)
for i, (name, win, linux) in enumerate([("a", "RCX", "RDI"), ("b", "RDX", "RSI"), ("c", "R8", "RDX")]):
    y = 70 - i * 23
    box(ax, 26, y, 7, 13, name, fc=AMBER, mono=True, weight="bold")
    box(ax, 37, y, 14, 13, win, fc=BLUE, mono=True, size=15)
    box(ax, 63, y, 14, 13, linux, fc=GREEN, mono=True, size=15)
    arrow(ax, 21, 51, 25.3, y + 6.5)
box(ax, 37, 3, 40, 12, "результат функції: RAX", fc=RED, weight="bold")
ax.text(89, 51, "порядок регістрів\nзадає угода\nпро виклики\n(calling convention)", ha="center", va="center", fontsize=12)
save(fig, __file__)
