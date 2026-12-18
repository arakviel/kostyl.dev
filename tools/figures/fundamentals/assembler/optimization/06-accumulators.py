"""Одна сума проти чотирьох: які додавання чекають одне на одного."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import BLUE, GREEN, GREY, arrow, box, canvas, save

fig, ax = canvas(12, 5.6)

ax.text(0, 95, "Одна сума: вісім додавань стоять у черзі", fontsize=14, fontweight="bold")
for i in range(8):
    x = 2 + i * 12.3
    box(ax, x, 74, 8.4, 9, f"+ a[{i}]", fc=BLUE, mono=True, size=12)
    if i < 7:
        arrow(ax, x + 9, 78.5, x + 11.8, 78.5)
ax.text(2, 67, "щонайменше 8 тактів: по одному на кожне додавання", fontsize=12)

ax.text(0, 54, "Чотири суми: чотири черги по два додавання", fontsize=14, fontweight="bold")
for k, reg in enumerate(["rax", "r9", "r10", "r11"]):
    y = 40 - k * 11
    ax.text(2, y + 4, reg, fontsize=12.5, fontfamily="DejaVu Sans Mono", va="center")
    for j, i in enumerate((k, k + 4)):
        x = 10 + j * 14
        box(ax, x, y, 9, 8, f"+ a[{i}]", fc=GREEN, mono=True, size=12)
    arrow(ax, 19.6, y + 4, 23.4, y + 4)
    arrow(ax, 33.6, y + 4, 47, 23.5)
box(ax, 48, 17.5, 22, 12, "скласти\nчотири суми", fc=GREY, size=12)
ax.text(74, 23.5, "черга в 4 рази\nкоротша", fontsize=12.5, va="center")
save(fig, __file__)
