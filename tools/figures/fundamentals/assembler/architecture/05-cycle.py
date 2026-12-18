"""Цикл «вибірка — декодування — виконання» на байтах функції calc (лістинг ml64)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, arrow, box, canvas, plt, save

fig, ax = canvas(10, 4.4)
ax.text(2, 95, "Байти calc у пам'яті", fontsize=13, fontweight="bold", va="center")
cells = [("+0", "48 8B C1"), ("+3", "48 03 C2"), ("+6", "49 2B C0"), ("+9", "C3")]
for i, (offset, code) in enumerate(cells):
    x = 2 + i * 24.5
    box(ax, x, 70, 21, 14, code, fc=AMBER if i == 1 else GREY, mono=True, size=14)
    ax.text(x + 10.5, 65, offset, ha="center", va="center", fontsize=11)
ax.text(37, 95, "RIP = +3", ha="center", va="center", fontsize=12, fontweight="bold")
arrow(ax, 37, 91.5, 37, 85.5)

steps = [
    ("Вибірка", "прочитати байти\nза адресою з RIP\n48 03 C2", BLUE),
    ("Декодування", "розпізнати команду\nта операнди\nadd rax, rdx", GREEN),
    ("Виконання", "RAX = RAX + RDX\nоновити RFLAGS\nRIP = +6", AMBER),
]
for i, (title, text, color) in enumerate(steps):
    x = 2 + i * 34
    box(ax, x, 6, 28, 36, "", fc=color)
    ax.text(x + 14, 35, title, ha="center", va="center", fontsize=14, fontweight="bold")
    ax.text(x + 14, 18, text, ha="center", va="center", fontsize=12, linespacing=1.5)
    if i < 2:
        arrow(ax, x + 29, 24, x + 33.4, 24)
arrow(ax, 84, 44.5, 63, 44.5, rad=0.25)
ax.text(73, 56, "далі — наступна інструкція", ha="center", va="center", fontsize=11)
save(fig, __file__)
plt.close(fig)
