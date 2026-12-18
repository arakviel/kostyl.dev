"""Куди кладуть перші вісім цілих параметрів у Windows x64 та System V."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, INK, box, canvas, save  # noqa: E402

fig, ax = canvas(12, 3.6)
names = [f"{i}-й" for i in range(1, 9)]
win = ["RCX", "RDX", "R8", "R9", "[rsp+40]", "[rsp+48]", "[rsp+56]", "[rsp+64]"]
lin = ["RDI", "RSI", "RDX", "RCX", "R8", "R9", "[rsp+8]", "[rsp+16]"]
x0, w, gap = 17, 9.2, 0.9
ax.text(1, 84, "Параметр", fontsize=13, va="center", weight="bold")
ax.text(1, 52, "Windows x64", fontsize=13, va="center", weight="bold")
ax.text(1, 20, "System V", fontsize=13, va="center", weight="bold")
for i in range(8):
    x = x0 + i * (w + gap)
    box(ax, x, 77, w, 14, names[i], fc=GREY, size=13)
    box(ax, x, 45, w, 14, win[i], fc=BLUE if i < 4 else AMBER, mono=True, size=11.5)
    box(ax, x, 13, w, 14, lin[i], fc=BLUE if i < 6 else AMBER, mono=True, size=11.5)
ax.text(x0, 2, "Синім — регістри, жовтим — стек (адреса відносно RSP на вході у функцію)", fontsize=12)
save(fig, __file__)
