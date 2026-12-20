"""Порівняння main..branch (2 крапки) vs main...branch (3 крапки)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import AMBER, BLUE, GREEN, INK, arrow, box, canvas, save

fig, ax = canvas(11.5, 4.1)
ax.text(50, 93, "Порівняння main..feat і main...feat, коли main пішов уперед", ha="center", fontsize=14, fontweight="bold", color=INK)

box(ax, 10, 46, 12, 20, "C1\nbase", fc=BLUE, size=10.5)
box(ax, 34, 62, 12, 20, "C2\nmain", fc=AMBER, size=10.5)
box(ax, 34, 28, 12, 20, "F1\nfeat", fc=GREEN, size=10.5)
box(ax, 58, 28, 12, 20, "F2\nfeat", fc=GREEN, size=10.5)
arrow(ax, 22.5, 60, 33.5, 72)
arrow(ax, 22.5, 52, 33.5, 38)
arrow(ax, 46.5, 38, 57.5, 38)

box(ax, 74, 58, 23, 24, "main..feat\n(2 крапки)\nC2 vs F2\n(зачепить і зміни C2!)", fc=AMBER, size=9.2)
box(ax, 74, 26, 23, 24, "main...feat\n(3 крапки)\nC1 vs F2\n(лише зміни гілки feat)", fc=GREEN, size=9.2)

ax.text(50, 10, "Для перевірки змін перед Pull Request використовуйте git diff main...feat (три крапки).",
        ha="center", fontsize=10.5, color=INK)
save(fig, __file__)
