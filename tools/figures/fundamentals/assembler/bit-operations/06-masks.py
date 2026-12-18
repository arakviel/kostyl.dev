"""Маска прав доступу: значення 13 з прикладу perms (результат 3)."""
from _grid import *  # noqa: F403

fig, ax = grid(31, 13.6, 0.44)
names = ["HIDDEN", "EXEC", "WRITE", "READ"]
x0 = 10.0
for i, n in enumerate(names):
    cell(ax, x0 + i * 2.6, 12.0, n, fc=GREY, w=2.6, h=0.9, size=11)
    text(ax, x0 + i * 2.6 + 1.3, 11.4, f"біт {3 - i}", size=11, ha="center", color=MUTED)


def row(y, label, value, marked=(), color=AMBER, note=""):
    text(ax, 0.3, y + 0.55, label, size=14, mono=True)
    for i in range(4):
        bit = value >> (3 - i) & 1
        cell(ax, x0 + i * 2.6, y, str(bit), fc=color if (3 - i) in marked else "white", w=2.6, h=1.1, size=16)
    text(ax, 21.4, y + 0.55, note, size=12.5)


row(9.8, "rax = 13", 13, note="прийшли права")
row(8.0, "or  0010", 15, marked=(1,), color=GREEN, note="встановити WRITE")
row(6.2, "and 1011", 11, marked=(2,), color=RED, note="скинути EXEC (~0100)")
row(4.4, "xor 1000", 3, marked=(3,), color=BLUE, note="перемкнути HIDDEN")
text(ax, 0.3, 2.6, "результат: 0011 = 3 (READ і WRITE)", size=15, weight="bold")
text(ax, 0.3, 1.3, "Біти, де в масці or і xor стоїть 0, а в масці and — 1, не змінюються.", size=13)
save(fig, __file__)
