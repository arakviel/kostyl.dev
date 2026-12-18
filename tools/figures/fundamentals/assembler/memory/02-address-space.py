import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, RED, arrow, box, canvas, save

fig, ax = canvas(12.5, 6.6)
ax.text(28, 98, "Адресний простір процесу", ha="center", fontsize=15, fontweight="bold")
ax.text(63, 98, "Права", ha="center", fontsize=13, fontweight="bold")
ax.text(87, 98, "Запуск 1 на Linux", ha="center", fontsize=13, fontweight="bold")

rows = [
    (86, 9, "стек: локальні, адреси повернення", AMBER, "читати, писати", "0x7ffc2d507128"),
    (70, 11, "вільні адреси (не відображені)", "#FFFFFF", "немає доступу", ""),
    (55, 10, "купа: new, malloc", GREEN, "читати, писати", "0x56079d0992c0"),
    (43, 9, ".data і .bss: змінні", BLUE, "читати, писати", "0x5607799e7010"),
    (31, 9, ".rodata / .const: константи", GREY, "лише читати", ""),
    (19, 9, ".text / .code: інструкції", RED, "читати, виконувати", "0x5607799e4480"),
    (7, 9, "нульова сторінка: пастка для null", "#FFFFFF", "немає доступу", ""),
]
for y, h, text, color, rights, address in rows:
    box(ax, 6, y, 44, h, text, fc=color, size=12, ls="--" if color == "#FFFFFF" else "-")
    ax.text(63, y + h / 2, rights, ha="center", va="center", fontsize=12)
    ax.text(87, y + h / 2, address, ha="center", va="center", fontsize=12.5, fontfamily="DejaVu Sans Mono")

arrow(ax, 3, 94, 3, 72)
ax.text(1.2, 83, "стек росте вниз", rotation=90, va="center", ha="center", fontsize=11.5)
arrow(ax, 3, 55, 3, 68)
ax.text(1.2, 60, "купа вгору", rotation=90, va="center", ha="center", fontsize=11.5)
ax.text(28, 0, "внизу малі адреси, угорі великі", ha="center", fontsize=11.5, color="#475569")
save(fig, __file__)
