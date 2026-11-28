"""Схема 2: RBAC — Користувачі -> Ролі -> Дозволи (Permissions)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save

fig, ax = canvas(11, 5.0)

ax.text(15, 92, "Користувачі", ha="center", fontsize=12.5, fontweight="bold", color=INK)
ax.text(49, 92, "Ролі (Claims)", ha="center", fontsize=12.5, fontweight="bold", color=INK)
ax.text(84, 92, "Дозволи (Permissions)", ha="center", fontsize=12.5, fontweight="bold", color=INK)

# Користувачі
box(ax, 3, 66, 24, 15, "Аліса\nalice@corp.local", fc=GREY, size=10.5, weight="bold")
box(ax, 3, 41, 24, 15, "Боб\nbob@corp.local", fc=GREY, size=10.5, weight="bold")
box(ax, 3, 16, 24, 15, "Дейв\ndave@corp.local", fc=GREY, size=10.5, weight="bold")

# Ролі
box(ax, 38, 66, 22, 15, "admin", fc=RED, ec="#DC2626", mono=True, size=11.5, weight="bold")
box(ax, 38, 41, 22, 15, "editor", fc=AMBER, ec="#D97706", mono=True, size=11.5, weight="bold")
box(ax, 38, 16, 22, 15, "viewer", fc=BLUE, ec=ACCENT, mono=True, size=11.5, weight="bold")

# Дозволи
box(ax, 70, 72, 28, 12, "DocumentDelete\nTeamManage", fc=RED, ec="#DC2626", mono=True, size=10, weight="bold")
box(ax, 70, 44, 28, 12, "DocumentWrite\nDocumentPublish", fc=AMBER, ec="#D97706", mono=True, size=10, weight="bold")
box(ax, 70, 16, 28, 12, "DocumentRead", fc=GREEN, ec="#16A34A", mono=True, size=10.5, weight="bold")

# Зв'язки користувач -> роль
arrow(ax, 27.5, 73.5, 37.5, 73.5)
arrow(ax, 27.5, 48.5, 37.5, 48.5)
arrow(ax, 27.5, 23.5, 37.5, 23.5)

# Зв'язки роль -> дозволи
arrow(ax, 60.5, 76, 69.5, 78, color="#DC2626")
arrow(ax, 60.5, 72, 69.5, 52, color="#DC2626")
arrow(ax, 60.5, 68, 69.5, 24, color="#DC2626")

arrow(ax, 60.5, 50, 69.5, 50, color="#D97706")
arrow(ax, 60.5, 45, 69.5, 22, color="#D97706")

arrow(ax, 60.5, 22, 69.5, 21, color="#16A34A")

ax.text(50, 4, "Усі права задаються через роль: користувач отримує об'єднання дозволів своїх ролей",
        ha="center", fontsize=10.5, color="#475569")

save(fig, __file__)
