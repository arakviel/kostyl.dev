"""Де функція може тримати дані без sub rsp."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, INK, RED, box, canvas, save  # noqa: E402

fig, ax = canvas(12, 5.2)


def column(x, title, rows, rsp_y):
    ax.text(x + 17, 97, title, ha="center", fontsize=14, weight="bold")
    h = 9.5
    for i, (text, color) in enumerate(rows):
        y = 86 - (i + 1) * (h + 0.8)
        box(ax, x, y, 36, h, text, fc=color, size=11.5)


column(6, "Windows x64", [
    ("пам'ять викликаючої функції", GREY),
    ("тіньовий простір: [rsp+8] ... [rsp+32]", GREEN),
    ("адреса повернення: [rsp]", RED),
    ("нижче RSP: не гарантовано", GREY),
], 0)
column(58, "System V AMD64", [
    ("пам'ять викликаючої функції", GREY),
    ("адреса повернення: [rsp]", RED),
    ("червона зона: [rsp-1] ... [rsp-128]", GREEN),
    ("нижче: переривання змінить", GREY),
], 0)
ax.text(24, 24, "Власний тіньовий простір:\nлише в межах 32 байтів", ha="center", fontsize=12, va="center")
ax.text(76, 24, "Червона зона:\nлише у функції, що нічого не викликає", ha="center", fontsize=12, va="center")
save(fig, __file__)
