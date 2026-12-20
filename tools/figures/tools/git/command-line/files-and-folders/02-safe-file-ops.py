"""Схема наслідків cp / mv / rm та чек-лист перевірки перед видаленням."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import AMBER, BLUE, GREEN, INK, RED, arrow, box, canvas, save

fig, ax = canvas(12, 4.9)

ax.text(50, 94, "Безпечний порядок роботи з файлами та командами cp, mv, rm",
        ha="center", va="center", fontsize=14, fontweight="bold", color=INK)

steps = [
    (2.5, 54, 21, 30, "1. pwd\nДе я зараз?\n(перевірка папки)", BLUE),
    (27.5, 54, 21, 30, "2. ls / ls -a\nЯкі файли\nпотраплять під дію?", BLUE),
    (52.5, 54, 21, 30, "3. Дія\ncp -i / mv -i / rm\n(конкретне ім'я)", AMBER),
    (77.5, 54, 20, 30, "4. ls\nПотрібне на місці,\nзайве зникло?", GREEN),
]
for x, y, w, h, label, fc in steps:
    box(ax, x, y, w, h, label, fc=fc, size=11)
arrow(ax, 24.0, 69, 27.0, 69)
arrow(ax, 49.0, 69, 52.0, 69)
arrow(ax, 74.0, 69, 77.0, 69)

box(ax, 2.5, 7, 29.5, 36,
    "cp a.html b.html\n\nКопіює файл.\nЯкщо b.html вже існує —\nмовчки перезаписує\n(без опції -i).",
    fc=BLUE, size=10.5)
box(ax, 35.2, 7, 29.5, 36,
    "mv a.html dir/\n\nПереміщує або перейменовує.\nСтаре місце зникає;\nнаявний файл\nперезаписується.",
    fc=AMBER, size=10.5)
box(ax, 68.0, 7, 29.5, 36,
    "rm file / rm -r dir\n\nВидаляє БЕЗ кошика.\nrm *.png у чужій папці\nзнищить чужі файли\nбез підтвердження.",
    fc=RED, size=10.5)

save(fig, __file__)
