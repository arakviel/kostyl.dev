"""Схема 2: Серверний цикл LongPollForNotifications із Task.Delay та CancellationToken."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, RED, arrow, box, canvas, save

fig, ax = canvas(12, 5.6)

box(ax, 2, 68, 25, 18, "GET /notifications/poll\ncheckFrom, deadline = +30 с", fc=BLUE, ec=ACCENT, size=8.8, weight="bold")
arrow(ax, 27.5, 77, 33.5, 77)

box(ax, 34, 68, 25, 18, "Запит до SQLite\nCreatedAt > checkFrom\n(AsNoTracking)", fc=GREY, size=9.2, weight="bold")

# Гілка 1: є дані
arrow(ax, 59.5, 79, 71, 79, label="Count > 0", size=9, color="#16A34A")
box(ax, 71.5, 70, 26.5, 17, "200 OK\n[нові нотифікації]", fc=GREEN, ec="#16A34A", size=9.5, weight="bold")

# Гілка 2: порожньо -> Task.Delay
arrow(ax, 46.5, 67.5, 46.5, 49)
ax.text(47.8, 58, "порожньо", ha="left", va="center", fontsize=9, color="#475569", fontweight="bold")
box(ax, 34, 29, 25, 19, "Task.Delay(2 с, ct)\nПауза між запитами\nдо бази даних", fc=AMBER, ec="#D97706", size=9.2, weight="bold")

# Повернення в цикл
ax.annotate("", xy=(33.5, 73), xytext=(33.5, 38.5),
            arrowprops=dict(arrowstyle="-|>", color=ACCENT, lw=1.5, connectionstyle="arc3,rad=-0.42"))
ax.text(16.5, 52, "UtcNow < deadline\n(повтор перевірки)", ha="center", va="center",
        fontsize=8.8, color=ACCENT, fontweight="bold")

# Гілка скасування клієнтом
arrow(ax, 59.5, 41, 71, 47)
ax.text(65, 50.5, "клієнт\nвід'єднався", ha="center", va="center", fontsize=8.5, color="#DC2626",
        bbox=dict(fc="white", ec="none", pad=1))
box(ax, 71.5, 39, 26.5, 16, "OperationCanceledException\n-> 204 No Content", fc=RED, ec="#DC2626", size=8.6, weight="bold")

# Гілка таймауту
arrow(ax, 59.5, 33, 71, 20)
ax.text(64.5, 21.5, "таймаут\n30 с", ha="center", va="center", fontsize=8.5, color="#475569",
        bbox=dict(fc="white", ec="none", pad=1))
box(ax, 71.5, 11, 26.5, 16, "200 OK []\n(порожній масив)", fc=GREY, size=9.5, weight="bold")

save(fig, __file__)
