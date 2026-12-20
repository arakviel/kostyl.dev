"""Внутрішня будова об'єктів Git: HEAD -> main -> commit -> tree -> blob."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import AMBER, BLUE, GREEN, GREY, INK, arrow, box, canvas, save

fig, ax = canvas(11.5, 4.1)
ax.text(50, 94, "Внутрішні об'єкти у .git/ для коміту 4670d9b", ha="center", fontsize=14, fontweight="bold", color=INK)

box(ax, 3, 56, 15, 18, "HEAD\n(ref: main)", fc=BLUE, mono=True, size=10)
box(ax, 23, 56, 18, 18, "refs/heads/\nmain", fc=AMBER, mono=True, size=10)
box(ax, 47, 50, 24, 30, "commit\n4670d9b\nparent: c7e5902\nauthor: Iryna", fc=BLUE, mono=True, size=9.5)
arrow(ax, 18.5, 65, 22.5, 65)
arrow(ax, 41.5, 65, 46.5, 65)

box(ax, 47, 14, 24, 22, "tree 0bc6d85\nindex.html -> ...\ncss/ -> ...", fc=GREEN, mono=True, size=9.5)
arrow(ax, 59, 49.0, 59, 36.8)
ax.text(60.8, 43, "tree", ha="left", va="center", fontsize=9.5, fontfamily="DejaVu Sans Mono", color=INK)

box(ax, 78, 56, 19, 18, "blob\nindex.html\n(вміст файлу)", fc=GREY, mono=True, size=9.5)
box(ax, 78, 30, 19, 18, "tree\ncss/", fc=GREEN, mono=True, size=9.5)
box(ax, 78, 6, 19, 16, "blob\nstyle.css", fc=GREY, mono=True, size=9.5)

arrow(ax, 71.5, 27, 77.5, 62)
arrow(ax, 71.5, 24, 77.5, 39)
arrow(ax, 87.5, 29.5, 87.5, 22.5)

box(ax, 3, 14, 38, 22,
    "parent c7e5902 -> 88e3939 -> ...\nКожен об'єкт ідентифікується\nSHA-1 хешем свого вмісту\n(у Git є також режим SHA-256).",
    fc="#F8FAFC", ec="#CBD5E1", size=9.5)
arrow(ax, 46.5, 54, 41.5, 30, ls="--")

save(fig, __file__)
