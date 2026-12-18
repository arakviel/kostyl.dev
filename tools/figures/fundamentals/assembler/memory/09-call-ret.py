import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, arrow, box, canvas, save

fig, ax = canvas(12.5, 5.2)
ax.text(17, 96, "код", ha="center", fontsize=14, fontweight="bold")
ax.text(80, 96, "стек під час роботи to_seconds", ha="center", fontsize=14, fontweight="bold")

code = [(80, "calc:", GREY), (70, "  call to_seconds", BLUE), (60, "  ret            ← B", AMBER),
        (42, "to_seconds:", GREY), (32, "  call to_minutes", BLUE), (22, "  imul rax, rax, 60  ← C", GREEN),
        (12, "  ret", GREY)]
for y, text, color in code:
    box(ax, 2, y, 37, 8, text, fc=color, mono=True, size=12.5, align="left")

box(ax, 66, 68, 30, 11, "A: повернення в main", fc=GREY, size=12.5)
box(ax, 66, 54, 30, 11, "B: повернення в calc", fc=AMBER, size=12.5)
box(ax, 66, 40, 30, 11, "C: в to_seconds", fc=GREEN, size=12.5)
arrow(ax, 61, 45.5, 65, 45.5, color="#2563EB", lw=2)
ax.text(60, 45.5, "RSP", ha="right", va="center", fontsize=13, color="#2563EB", fontweight="bold")
ax.text(81, 30, "call: покласти адресу наступної\nінструкції та перейти\n\nret: зняти адресу з вершини\nта перейти за нею",
        ha="center", va="top", fontsize=12.5)
save(fig, __file__)
