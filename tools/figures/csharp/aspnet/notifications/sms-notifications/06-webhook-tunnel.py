import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, plt, save  # noqa: E402,F401

fig, ax = canvas(12, 5.6)

# Без тунелю: запит провайдера не має куди прийти
ax.text(1, 95, "Без тунелю", fontsize=15, fontweight="bold")
box(ax, 1, 69, 20, 17, "Провайдер SMS\nв інтернеті", GREEN)
box(ax, 72, 69, 27, 17, "Ваш комп'ютер\nlocalhost:5140", BLUE)
arrow(ax, 22.5, 77.5, 45, 77.5, color="#DC2626")
ax.text(47, 77.5, "localhost провайдера —\nце його власний сервер", fontsize=12, va="center", color="#DC2626")

# З тунелем
ax.text(1, 56, "З тунелем", fontsize=15, fontweight="bold")
box(ax, 1, 27, 20, 17, "Провайдер SMS\nв інтернеті", GREEN)
box(ax, 34, 27, 26, 17, "Сервіс тунелю\nhttps://….devtunnels.ms", AMBER, size=12)
box(ax, 75, 27, 24, 17, "Агент тунелю\nна вашому комп'ютері", GREY, size=12)
box(ax, 75, 2, 24, 14, "Застосунок\nlocalhost:5140", BLUE)
arrow(ax, 22.5, 35.5, 32.5, 35.5, label="POST", size=12)
arrow(ax, 74, 35.5, 61.5, 35.5, color=ACCENT)
ax.text(67.8, 40, "з'єднання\nвід агента", ha="center", va="bottom", fontsize=11, color=ACCENT)
arrow(ax, 61.5, 29.5, 74, 29.5)
ax.text(67.8, 26, "запити", ha="center", va="top", fontsize=11)
arrow(ax, 87, 26, 87, 17.5)

save(fig, __file__)
