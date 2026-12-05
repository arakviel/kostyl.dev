"""Схема 1: Short Polling (холості запити й затримка) vs Long Polling (утримання з'єднання)."""
import sys
from pathlib import Path

from matplotlib.patches import Rectangle

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save

fig, ax = canvas(11.5, 5.8)

# Верхня гілка: Short Polling
ax.text(2.5, 94, "Short Polling (інтервал 5 с): холості запити й фіксована затримка",
        fontsize=11.5, fontweight="bold", color=INK)

box(ax, 2.5, 67, 13, 18, "Клієнт /\nСервер", fc=BLUE, size=9.8, weight="bold")
ax.plot([16, 97], [76, 76], color="#CBD5E1", lw=1.4, ls="--", zorder=0)

for x, t_txt, resp, fc, ec in [
    (22, "t = 0 с", "count: 0", GREY, INK),
    (40, "t = 5 с", "count: 0", GREY, INK),
    (58, "t = 10 с", "count: 0", GREY, INK),
    (86, "t = 15 с", "count: 1", GREEN, "#16A34A"),
]:
    box(ax, x - 6, 80, 12, 8, resp, fc=fc, ec=ec, mono=True, size=8.8, weight="bold")
    ax.plot([x, x], [64, 80], color=ec, lw=1.6)
    ax.text(x, 60.5, t_txt, ha="center", va="center", fontsize=8.8, color="#475569", fontweight="bold")

# Подія о t = 11 с
box(ax, 65, 65, 14, 9, "Подія в БД\n(t = 11 с)", fc=AMBER, ec="#D97706", size=8.8, weight="bold")
ax.annotate("", xy=(85, 69.5), xytext=(79.5, 69.5),
            arrowprops=dict(arrowstyle="-|>", color="#DC2626", lw=1.4, ls="--"))
ax.text(72, 59.5, "Затримка 4 с", ha="center", va="center", fontsize=8.5, color="#DC2626", fontweight="bold")

# Розділювач
ax.plot([2, 98], [52, 52], color="#CBD5E1", lw=1.2, ls="--")

# Нижня гілка: Long Polling
ax.text(2.5, 45, "Long Polling (таймаут 30 с): утримання запиту й миттєва реакція",
        fontsize=11.5, fontweight="bold", color="#166534")

box(ax, 2.5, 16, 13, 18, "Клієнт /\nСервер", fc=GREEN, ec="#16A34A", size=9.8, weight="bold")
ax.plot([16, 97], [25, 25], color="#CBD5E1", lw=1.4, ls="--", zorder=0)

# Утримання з'єднання від t=0 до t=11
ax.add_patch(Rectangle((20, 21), 46, 8, fc="#EEF2FF", ec="#4F46E5", lw=1.3))
ax.text(43, 25, "HTTP-з'єднання відкрите (очікування події...)",
        ha="center", va="center", fontsize=9.2, color="#3730A3", fontweight="bold")
ax.text(20, 12, "t = 0 с (GET /poll)", ha="center", va="center", fontsize=8.8, color="#475569", fontweight="bold")

# Подія і миттєва відповідь
box(ax, 67, 29, 14, 10, "Подія в БД\n-> 200 OK!", fc=GREEN, ec="#16A34A", size=9, weight="bold")
ax.text(67, 12, "t = 11 с", ha="center", va="center", fontsize=8.8, color="#166534", fontweight="bold")

# Новий запит одразу після відповіді
ax.add_patch(Rectangle((83, 21), 14, 8, fc="#EEF2FF", ec="#4F46E5", lw=1.3, ls="--"))
ax.text(90, 25, "Новий GET", ha="center", va="center", fontsize=8.8, color="#3730A3", fontweight="bold")
arrow(ax, 81.2, 25, 82.8, 25, color="#16A34A", lw=1.5)

save(fig, __file__)
