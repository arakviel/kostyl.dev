"""Чому git rm --cached не прибирає секрет із минулих комітів."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import AMBER, BLUE, GREEN, INK, RED, arrow, box, canvas, save

fig, ax = canvas(11.5, 3.6)
ax.text(50, 92, "Історія після git rm --cached config.local.txt", ha="center", fontsize=14, fontweight="bold", color=INK)

nodes = [
    (4, 34, 26, 38, "88e3939\nDarken accent\n\n(файлу ще немає)", BLUE),
    (37, 34, 26, 38, "c7e5902\nAdd local config\n\nСЕКРЕТ У ІСТОРІЇ!", RED),
    (70, 34, 26, 38, "4670d9b\nStop tracking config\n\nвидалено лише в HEAD", AMBER),
]
for x, y, w, h, label, fc in nodes:
    box(ax, x, y, w, h, label, fc=fc, mono=False, size=10.2)
arrow(ax, 30.5, 53, 36.5, 53)
arrow(ax, 63.5, 53, 69.5, 53)

box(ax, 12, 6, 76, 18,
    "Висновок: git rm --cached + .gitignore припиняють відстеження на майбутнє,\n"
    "але c7e5902 залишається в .git/. Розкритий пароль або ключ треба відкликати й змінити.",
    fc=GREEN, size=10.3)

save(fig, __file__)
