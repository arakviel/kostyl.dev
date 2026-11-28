"""Схема 4: Граф відносин ReBAC і анатомія кортежу (Zanzibar tuple)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save

fig, ax = canvas(11, 5.4)

ax.text(50, 94, "ReBAC: пошук шляху в графі відносин", ha="center",
        fontsize=13, fontweight="bold", color=INK)

# Користувачі
box(ax, 3, 66, 19, 14, "user:bob", fc=BLUE, ec=ACCENT, mono=True, size=11, weight="bold")
box(ax, 3, 38, 19, 14, "user:dave", fc=GREEN, ec="#16A34A", mono=True, size=11, weight="bold")
box(ax, 3, 12, 19, 14, "user:carol", fc=GREY, ec="#64748B", mono=True, size=11, weight="bold")

# Команда
box(ax, 38, 48, 24, 15, "team:engineering", fc=AMBER, ec="#D97706", mono=True, size=10.5, weight="bold")

# Документи
box(ax, 76, 58, 22, 15, "document:1\nАрхітектура API", fc=GREEN, ec="#16A34A", size=10.5, weight="bold")
box(ax, 76, 16, 22, 15, "document:3\nФін. звіт Q4", fc=GREY, ec="#64748B", size=10.5, weight="bold")

# Ребра графа
arrow(ax, 22.5, 76, 75.5, 69, label="owner (прямий доступ)", size=10, color=ACCENT)
arrow(ax, 22.5, 70, 37.5, 59, color="#64748B")
arrow(ax, 22.5, 46, 37.5, 53, label="member", size=10, color="#16A34A", lw=2.2)
arrow(ax, 62.5, 57, 75.5, 63, label="viewer", size=10, color="#16A34A", lw=2.2)
arrow(ax, 22.5, 19, 75.5, 23, label="owner", size=10, color="#64748B")

# Анатомія кортежу знизу
box(ax, 28, 2, 68, 10,
    "Кортеж у БД:  document:1  #  viewer  @  team:engineering#member",
    fc="#F8FAFC", ec=ACCENT, mono=True, size=10, weight="bold")

save(fig, __file__)
