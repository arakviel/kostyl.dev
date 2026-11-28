"""Схема 1: Три моделі контролю доступу на одному питанні."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save

fig, ax = canvas(11, 5.0)

ax.text(50, 93, "Одне питання — три різні способи перевірки доступу",
        ha="center", fontsize=13.5, fontweight="bold", color=INK)
box(ax, 25, 76, 50, 11, "Запит: чи може Боб редагувати документ #1?",
    fc=GREY, size=11.5, weight="bold")

# 3 колонки
cols = [
    (3,  BLUE,  ACCENT,   "RBAC (Ролі)",
     "Питання:\n«Яка роль у Боба?»\n\nrole == editor\n-> так / ні",
     "Швидко, але не знає,\nчий це документ"),
    (36, AMBER, "#D97706","ABAC (Атрибути)",
     "Питання:\n«Чи збігаються атрибути?»\n\nowner == bob\nAND status == draft",
     "Точні правила за\nвластивостями даних"),
    (69, GREEN, "#16A34A","ReBAC (Відносини)",
     "Питання:\n«Чи є шлях у графі?»\n\nbob -> member -> team\nteam -> editor -> doc:1",
     "Гнучкий sharing,\nгрупи та ієрархії"),
]

for x, fc, ec, title, body, footer in cols:
    arrow(ax, 50, 75.5, x + 14, 66.5, color=ec)
    box(ax, x, 57, 28, 9, title, fc=fc, ec=ec, size=11.5, weight="bold")
    box(ax, x, 24, 28, 31, body, fc="#F8FAFC", ec=ec, size=10.2)
    box(ax, x, 6,  28, 14, footer, fc=fc, ec=ec, size=9.8, weight="bold")

save(fig, __file__)
