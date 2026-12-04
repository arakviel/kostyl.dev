"""Схема 1: Pull Model — затримка між подією в БД і наступним запитом клієнта."""
import sys
from pathlib import Path

from matplotlib.patches import Rectangle

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import AMBER, BLUE, GREEN, GREY, RED, arrow, box, canvas, save

fig, ax = canvas(11, 5.2)

lanes = [
    (78, "Клієнт\n(браузер)", BLUE),
    (50, "ASP.NET\nMinimal API", GREY),
    (22, "SQLite\n(Notifications)", GREEN),
]
for y, title, fc in lanes:
    box(ax, 2, y - 7, 17, 14, title, fc=fc, size=10.5, weight="bold")
    ax.plot([20, 97], [y, y], color="#CBD5E1", lw=1.4, ls="--", zorder=0)

for x, t_label in [(28, "t = 0 с"), (54, "t = 15 с (лайк)"), (80, "t = 60 с (оновлення)")]:
    ax.plot([x, x], [10, 92], color="#E2E8F0", lw=1.0, zorder=0)
    ax.text(x, 4, t_label, ha="center", va="center", fontsize=10, color="#475569", fontweight="bold")

arrow(ax, 25, 76, 25, 53, color="#2563EB", lw=1.8)
arrow(ax, 25, 48, 25, 25, color="#2563EB", lw=1.8)
arrow(ax, 31, 25, 31, 48, color="#64748B", lw=1.5, ls="--")
arrow(ax, 31, 53, 31, 76, color="#64748B", lw=1.5, ls="--")
box(ax, 20.5, 86, 15, 8, "GET -> count: 0", fc=GREY, size=9.5, mono=True)

box(ax, 45.5, 58, 17, 10, "Інший користувач\nпоставив лайк", fc=AMBER, ec="#D97706", size=9.5, weight="bold")
arrow(ax, 54, 57, 54, 29, color="#D97706", lw=1.8)
box(ax, 45.5, 13, 17, 8.5, "INSERT (IsRead = 0)", fc=AMBER, ec="#D97706", size=9, mono=True)

ax.add_patch(
    Rectangle((36, 72), 40, 11, fc=RED, ec="#DC2626", lw=1.2, ls="--", alpha=0.85)
)
ax.text(56, 77.5, "Вікно затримки: у БД вже є запис,\nале лічильник у UI досі показує 0",
        ha="center", va="center", fontsize=9.5, color="#991B1B", fontweight="bold")

arrow(ax, 78, 76, 78, 53, color="#16A34A", lw=1.8)
arrow(ax, 78, 48, 78, 25, color="#16A34A", lw=1.8)
arrow(ax, 84, 25, 84, 48, color="#16A34A", lw=1.6, ls="--")
arrow(ax, 84, 53, 84, 76, color="#16A34A", lw=1.6, ls="--")
box(ax, 74, 86, 17, 8, "GET -> count: 1", fc=GREEN, ec="#16A34A", size=9.5, mono=True, weight="bold")

save(fig, __file__)
