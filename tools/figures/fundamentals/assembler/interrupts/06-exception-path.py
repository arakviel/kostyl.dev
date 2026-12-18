import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save

fig, ax = canvas(12.5, 5.2)
ax.text(2, 93, "режим користувача", fontsize=13, fontweight="bold", color=ACCENT)
ax.text(30, 36, "режим ядра", fontsize=13, fontweight="bold", color="#DC2626")
ax.plot([0, 100], [43, 43], color=INK, lw=1.6, ls="--")

box(ax, 2, 70, 21, 15, "ваша інструкція\nidiv r9, r9 = 0", fc=BLUE, size=12)
box(ax, 4, 12, 21, 15, "IDT, вектор 0\nобробник ОС", fc=RED, size=12)
arrow(ax, 12, 69, 13, 28.5)
ax.text(14, 56, "виняток\n#DE", fontsize=11.5, va="center")

box(ax, 38, 12, 25, 15, "ядро зберігає регістри\nі вирішує, що це за подія", fc=GREY, size=12)
arrow(ax, 26.5, 19.5, 36.5, 19.5)

box(ax, 37, 70, 27, 15, "Windows: SEH\n__except, код 0xC0000094", fc=GREEN, size=12)
box(ax, 72, 70, 27, 15, "Linux: сигнал SIGFPE\nваш обробник", fc=GREEN, size=12)
arrow(ax, 48, 28.5, 49, 69)
arrow(ax, 61, 28.5, 80, 69)

box(ax, 72, 12, 27, 15, "обробника немає:\nпроцес завершується", fc=AMBER, size=12)
arrow(ax, 64.5, 19.5, 70.5, 19.5)
save(fig, __file__)
