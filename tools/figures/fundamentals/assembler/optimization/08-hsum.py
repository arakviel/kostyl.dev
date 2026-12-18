"""Горизонтальна сума: як із чотирьох сум отримати одну за допомогою pshufd і paddd."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, box, canvas, save

fig, ax = canvas(12, 5.2)
W, X0 = 9.5, 40


def lanes(y, values, color, label):
    ax.text(X0 - 2, y + 4, label, ha="right", va="center", fontsize=12, fontfamily="DejaVu Sans Mono")
    for i, v in enumerate(values):
        box(ax, X0 + (3 - i) * W + 0.5, y, W - 1, 8, str(v), fc=color, mono=True, size=13)


for i in range(4):
    ax.text(X0 + (3 - i) * W + W / 2, 95, str(i), ha="center", fontsize=11.5)
lanes(82, [28, 32, 36, 40], GREEN, "xmm0")
lanes(68, [36, 40, 28, 32], BLUE, "pshufd xmm1, xmm0, 4Eh")
lanes(54, [64, 72, 64, 72], GREEN, "paddd xmm0, xmm1")
lanes(36, [72, 64, 72, 64], BLUE, "pshufd xmm1, xmm0, 0B1h")
lanes(22, [136, 136, 136, 136], GREEN, "paddd xmm0, xmm1")
box(ax, X0 + 3 * W + 0.5, 3, W - 1, 8, "136", fc=AMBER, mono=True, size=13)
ax.text(X0 + 3 * W - 2, 7, "movd eax, xmm0", ha="right", va="center", fontsize=12, fontfamily="DejaVu Sans Mono")
ax.text(X0 + 4 * W + 3, 68, "половини\nмісцями", fontsize=12, va="center")
ax.text(X0 + 4 * W + 3, 36, "сусіди\nмісцями", fontsize=12, va="center")
ax.text(0, 7, "Далі залишок: 136 + 17 + 18 + 19 = 190", fontsize=12.5, va="center")
save(fig, __file__)
