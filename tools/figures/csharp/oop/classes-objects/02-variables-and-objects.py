"""Змінні (посилання) і об'єкти в купі."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(13, 5.8)
ax.text(2, 95, "Змінні (у стеку методу)", fontsize=14, fontweight="bold")
ax.text(58, 95, "Керована купа", fontsize=14, fontweight="bold")
box(ax, 2, 70, 28, 14, "dune", fc=BLUE, mono=True, size=14)
box(ax, 2, 44, 28, 14, "small", fc=BLUE, mono=True, size=14)
for x, y, t in [(58, 62, "title = \"Дюна\"\npages = 688"), (58, 30, "title = \"Маленький принц\"\npages = 96")]:
    box(ax, x, y, 38, 22, t, fc=GREEN, mono=True, size=12, align="left")
ax.text(59.5, 87, "об'єкт Book", fontsize=11, color="#475569")
ax.text(59.5, 55, "об'єкт Book", fontsize=11, color="#475569")
arrow(ax, 30.8, 77, 57.5, 76)
arrow(ax, 30.8, 51, 57.5, 42)
box(ax, 2, 18, 28, 14, "other\nnull", fc=AMBER, mono=True, size=13)
ax.text(34, 25, "посилання, яке нікуди не вказує", fontsize=11.5, color="#92400E")
ax.text(2, 4, "Змінна класу містить посилання. Сам об'єкт створює new і розміщує в купі.", fontsize=12, color="#334155")
save(fig, __file__)
