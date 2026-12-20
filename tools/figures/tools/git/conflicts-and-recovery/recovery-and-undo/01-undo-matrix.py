"""Матриця рішень: яку команду відновлення Git вибрати."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import AMBER, BLUE, GREEN, INK, RED, box, canvas, save

fig, ax = canvas(12, 4.6)
ax.text(50, 94, "Яку команду скасування обрати в Git", ha="center", fontsize=14, fontweight="bold", color=INK)

items = [
    (3, 52, 45, 31, "1. Незакомічений зіпсований файл\ngit restore css/style.css\n(ОБЕРЕЖНО: правки зникнуть назавжди;\nспочатку перевірте git diff!)", RED),
    (52, 52, 45, 31, "2. Помилково доданий у staging файл\ngit restore --staged notes.tmp\n(файл і правки на диску НЕ змінюються;\nлише знімається з підготовки)", AMBER),
    (3, 12, 45, 31, "3. Локальний (ненадісланий) коміт\ngit commit --amend (дрібна правка)\nабо git reset --soft/--mixed HEAD~1\n(--hard стирає робочі файли!)", BLUE),
    (52, 12, 45, 31, "4. Уже надісланий на GitHub коміт\nНовий коміт-фікс або git revert <hash>\n(додає зворотний коміт;\nісторія безпечно зберігається)", GREEN),
]
for x, y, w, h, label, fc in items:
    box(ax, x, y, w, h, label, fc=fc, size=10.3)

save(fig, __file__)
