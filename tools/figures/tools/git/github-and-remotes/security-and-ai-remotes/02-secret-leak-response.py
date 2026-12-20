"""Алгоритм дій при витоку секрету на GitHub."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import AMBER, BLUE, GREEN, INK, RED, arrow, box, canvas, save

fig, ax = canvas(11.5, 3.6)
ax.text(50, 92, "Порядок дій, якщо секрет потрапив на GitHub", ha="center", fontsize=14, fontweight="bold", color=INK)

steps = [
    (2.5, 36, 21, 38, "1. Відкликати\nабо змінити ключ\n(ПЕРШИЙ крок!)", RED),
    (27.5, 36, 21, 38, "2. Прибрати з коду\nперенести у .env,\nновий коміт + push", AMBER),
    (52.5, 36, 21, 38, "3. Перевірити логи\nчи не використано\nключ сторонніми", BLUE),
    (77.5, 36, 20, 38, "4. Чистка історії\ngit filter-repo\n(за потреби,\nз командою)", GREEN),
]
for x, y, w, h, text, fc in steps:
    box(ax, x, y, w, h, text, fc=fc, size=10.5)
for x1 in (24, 49, 74):
    arrow(ax, x1, 55, x1 + 3.0, 55)

box(ax, 14, 8, 72, 16, "Видалення рядка новим комітом НЕ робить старий ключ безпечним: його вже видно в історії.",
    fc="#F8FAFC", ec="#CBD5E1", size=10)
save(fig, __file__)
