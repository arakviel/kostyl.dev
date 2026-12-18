import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import *  # noqa: E402,F403

fig, ax = canvas(12, 4.8)
ax.add_patch(Rectangle((2, 6), 42, 84, fc="white", ec=INK, lw=1.8))
ax.text(23, 95, "Процесор", ha="center", fontsize=14, fontweight="bold")
ax.text(23, 82, "Регістри (registers)", ha="center", fontsize=12)
for i, (name, value) in enumerate([("RIP", "адреса інструкції"), ("RAX", "5"), ("RDI", "5"), ("RSI", "7"), ("RDX", "2")]):
    y = 68 - i * 10
    box(ax, 6, y, 9, 7.5, name, fc=AMBER if name == "RIP" else BLUE, mono=True, weight="bold")
    box(ax, 16, y, 24, 7.5, value, fc="white", mono=True, size=11)
box(ax, 6, 10, 34, 12, "АЛП (ALU): виконує\nдодавання, віднімання", fc=GREEN, size=12)
ax.add_patch(Rectangle((60, 6), 38, 84, fc="white", ec=INK, lw=1.8))
ax.text(79, 95, "Оперативна пам’ять (RAM)", ha="center", fontsize=14, fontweight="bold")
ax.text(79, 82, "байти інструкцій calc", ha="center", fontsize=12)
for i, (code, text) in enumerate([("48 89 F8", "mov rax, rdi"), ("48 01 F0", "add rax, rsi"), ("48 29 D0", "sub rax, rdx"), ("C3", "ret")]):
    y = 66 - i * 13
    box(ax, 63, y, 13, 9, code, fc=GREY, mono=True, size=12)
    box(ax, 78, y, 17, 9, text, fc="white", mono=True, size=11, ls="--")
arrow(ax, 59, 58, 45, 58)
ax.text(52, 61, "1. прочитати\nінструкцію", ha="center", va="bottom", fontsize=11)
ax.text(52, 40, "2. розпізнати\n3. виконати\n4. перейти\nдо наступної", ha="center", va="center", fontsize=11)
save(fig, __file__)
