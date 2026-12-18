"""Порядок обходу матриці 4x4 і кеш-лінії (умовно 4 числа в лінії)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, RED, box, canvas, save

fig, ax = canvas(12, 5.4)
COLORS = [BLUE, GREEN, AMBER, RED]
W = 5.0
X0 = 14


def strip(y, order, title, note):
    ax.text(0, y + 16.5, title, fontsize=14, fontweight="bold", va="center")
    ax.text(X0 - 1.2, y + 4, "порядок\nчитання", ha="right", va="center", fontsize=11.5)
    for i in range(16):
        r, c = divmod(i, 4)
        x = X0 + i * W + (i // 4) * 0.6
        box(ax, x + 0.3, y + 9, W - 0.6, 5, f"{r},{c}", fc=COLORS[r], size=11, mono=True)
        ax.text(x + W / 2, y + 4, str(order(r, c)), ha="center", va="center", fontsize=12.5)
    ax.text(X0, y - 2.5, note, fontsize=12, va="center")


ax.text(X0, 96, "Пам'ять: елементи «рядок,стовпець» ідуть рядок за рядком; колір — одна кеш-лінія", fontsize=12)
strip(64, lambda r, c: r * 4 + c + 1, "По рядках", "Чотири звернення підряд потрапляють в одну лінію: нова лінія раз на 4 кроки.")
strip(20, lambda r, c: c * 4 + r + 1, "По стовпцях", "Кожне наступне звернення потрапляє в іншу лінію: крок через цілий рядок.")
save(fig, __file__)
