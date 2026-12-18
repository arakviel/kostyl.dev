"""Таблиця переходів: номер гілки -> адреса в таблиці -> код."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import *  # noqa: E402,F403

fig, ax = canvas(11.5, 5.4)
box(ax, 1, 40, 14, 16, "op = 2\nу регістрі", fc=AMBER, size=13)
ax.text(36, 96, "таблиця: по 8 байтів на запис", ha="center", fontsize=13, fontweight="bold")
ax.text(83, 96, "код функції", ha="center", fontsize=13, fontweight="bold")
entries = ["op_add", "op_sub", "op_mul", "other", "op_double"]
codes = ["lea rax, [x + y]", "rax = x - y", "rax = x * y", "rax = -1", "rax = 2*(x + y)"]
for i, (name, code) in enumerate(zip(entries, codes)):
    y = 78 - i * 17
    hl = i == 2
    box(ax, 23, y, 26, 12, f"+{i * 8}: {name}", fc=BLUE if hl else GREY, mono=True, size=13)
    box(ax, 68, y, 30, 12, f"{name}:\n{code.replace('lea rax, [x + y]', 'rax = x + y')}",
        fc=GREEN if hl else GREY, mono=True, size=11.5)
arrow(ax, 16, 48, 22, 50, color=ACCENT, lw=2.2)
arrow(ax, 50, 50, 67, 50, color=ACCENT, lw=2.2)
ax.text(59, 55, "jmp", ha="center", fontsize=13, fontfamily="DejaVu Sans Mono", color=ACCENT)
ax.text(1, 27, "адреса запису:\nтаблиця + op · 8", fontsize=12.5, va="center")
save(fig, __file__)
