"""Схема 3: Три групи атрибутів в ABAC (Суб'єкт, Ресурс, Середовище)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save

fig, ax = canvas(11, 5.0)

ax.text(50, 93, "ABAC: рішення приймається на основі трьох груп атрибутів",
        ha="center", fontsize=13, fontweight="bold", color=INK)

# 3 групи атрибутів зліва
box(ax, 2, 63, 30, 22, "Суб'єкт (Subject)\nrole: editor\ndepartment: engineering\nclearance: internal",
    fc=BLUE, ec=ACCENT, size=10, align="left")
box(ax, 2, 35, 30, 22, "Ресурс (Resource)\nownerId: bob\nstatus: draft\nsensitivity: internal",
    fc=AMBER, ec="#D97706", size=10, align="left")
box(ax, 2, 7,  30, 22, "Середовище (Environment)\naction: Edit\ntime: робочі години\nIP: офісна мережа",
    fc=GREY, ec="#64748B", size=10, align="left")

# Policy Handler по центру
arrow(ax, 32.5, 74, 42.5, 54, color=ACCENT)
arrow(ax, 32.5, 46, 42.5, 46, color="#D97706")
arrow(ax, 32.5, 18, 42.5, 38, color="#64748B")

box(ax, 43, 30, 25, 32, "Authorization\nHandler\n\nisAdmin OR\n(isOwner AND\nstatus == draft)",
    fc="#F8FAFC", ec=INK, size=10.5, weight="bold")

# Результати справа
arrow(ax, 68.5, 52, 75.5, 62, color="#16A34A")
box(ax, 76, 54, 22, 18, "context.Succeed()\n-> 200 OK", fc=GREEN, ec="#16A34A", size=10.5, weight="bold")

arrow(ax, 68.5, 40, 75.5, 30, color="#DC2626")
box(ax, 76, 20, 22, 18, "context.Fail(reason)\n-> 403 Forbidden", fc=RED, ec="#DC2626", size=10.5, weight="bold")

save(fig, __file__)
