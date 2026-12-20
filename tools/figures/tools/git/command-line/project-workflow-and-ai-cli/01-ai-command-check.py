"""Цикл перевірки команди, запропонованої AI."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import AMBER, BLUE, GREEN, INK, RED, arrow, box, canvas, save

fig, ax = canvas(11.5, 3.8)
ax.text(50, 92, "Перевірка команди від AI перед запуском у терміналі",
        ha="center", va="center", fontsize=14, fontweight="bold", color=INK)

nodes = [
    (2, 42, 16, 34, "1. Контекст\nкоманда, shell,\npwd, ls,\nтекст помилки", BLUE),
    (22, 42, 16, 34, "2. Без секретів\nприбрати паролі,\nтокени й .env", RED),
    (42, 42, 16, 34, "3. Розбір\nзрозуміти кожен\nаргумент і опцію\n(--help / man)", AMBER),
    (62, 42, 16, 34, "4. Область дії\npwd + ls;\nзаборонити сліпий\nrm -rf / *", AMBER),
    (82, 42, 16, 34, "5. Верифікація\nls, cat, echo $?\nпісля запуску", GREEN),
]
for x, y, w, h, label, fc in nodes:
    box(ax, x, y, w, h, label, fc=fc, size=10.5)

for x1 in (18.6, 38.6, 58.6, 78.6):
    arrow(ax, x1, 59, x1 + 2.8, 59)

box(ax, 15, 10, 70, 18,
    "Правило зупинки: якщо у команді є rm, mv, *, -r або незрозуміла опція,\n"
    "команду НЕ запускають до повного пояснення її наслідків.",
    fc=RED, size=11)

save(fig, __file__)
