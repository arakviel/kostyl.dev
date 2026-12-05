"""Схема 1: Long Polling (перепідключення після кожної події) vs SSE (один постійний потік)."""
import sys
from pathlib import Path

from matplotlib.patches import Rectangle

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, BLUE, GREEN, GREY, INK, arrow, box, canvas, save

fig, ax = canvas(11.5, 5.4)

# Верхня гілка: Long Polling
ax.text(2.5, 93, "Long Polling: нове HTTP-з'єднання після кожної відповіді",
        fontsize=11.5, fontweight="bold", color=INK)

box(ax, 2.5, 65, 13, 18, "Клієнт /\nСервер", fc=GREY, size=9.8, weight="bold")
ax.plot([16, 97], [74, 74], color="#CBD5E1", lw=1.4, ls="--", zorder=0)

for x1, x2, lbl in [
    (19, 43, "GET #1 -> 200 (подія 1)"),
    (46, 70, "GET #2 -> 200 (подія 2)"),
    (73, 96, "GET #3 -> очікування..."),
]:
    ax.add_patch(Rectangle((x1, 69), x2 - x1, 10, fc="#EEF2FF", ec="#4F46E5", lw=1.2))
    ax.text((x1 + x2) / 2, 74, lbl, ha="center", va="center", fontsize=8.8, color="#3730A3", fontweight="bold")

ax.text(44.5, 62, "закриття\n+ новий GET", ha="center", va="center", fontsize=8.0, color="#64748B")
ax.text(71.5, 62, "закриття\n+ новий GET", ha="center", va="center", fontsize=8.0, color="#64748B")

# Розділювач
ax.plot([2, 98], [52, 52], color="#CBD5E1", lw=1.2, ls="--")

# Нижня гілка: SSE
ax.text(2.5, 44, "Server-Sent Events (SSE): одне відкрите з'єднання, сервер сам надсилає події",
        fontsize=11.5, fontweight="bold", color="#166534")

box(ax, 2.5, 15, 13, 18, "Клієнт /\nСервер", fc=GREEN, ec="#16A34A", size=9.8, weight="bold")
ax.add_patch(Rectangle((19, 19), 77, 10, fc="#ECFDF5", ec="#16A34A", lw=1.4))
ax.text(29, 24, "GET /notifications/stream", ha="center", va="center", fontsize=8.8, color="#166534", fontweight="bold",
        fontfamily="DejaVu Sans Mono")

for x, ev in [(47, "data: подія 1"), (67, "data: подія 2"), (86, "data: подія 3")]:
    box(ax, x - 7.5, 33, 15, 8.5, ev, fc=BLUE, ec=ACCENT, mono=True, size=8.5, weight="bold")
    arrow(ax, x, 32.5, x, 29.2, color=ACCENT, lw=1.4)

ax.text(57.5, 11, "Нуль перепідключень між подіями — лише текстовий потік text/event-stream",
        ha="center", va="center", fontsize=9.2, color="#166534", fontweight="bold")

save(fig, __file__)
