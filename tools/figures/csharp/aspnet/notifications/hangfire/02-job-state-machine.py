"""Життєвий цикл задачі в Hangfire: Scheduled -> Enqueued -> Processing -> Succeeded / Failed."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import AMBER, BLUE, GREEN, GREY, RED, arrow, box, canvas, save

fig, ax = canvas(13.2, 4.8)

# Верхній ряд станів
box(ax, 1, 62, 18, 22, "Scheduled\nSchedule(delay)", fc=AMBER, size=10.5)
box(ax, 25, 62, 18, 22, "Enqueued\nEnqueue() / черга", fc=BLUE, size=10.5)
box(ax, 50, 62, 20, 22, "Processing\nВоркер виконує", fc=GREY, size=10.5, weight="bold")
box(ax, 78, 62, 20, 22, "Succeeded\nУспішно завершено", fc=GREEN, size=10.5)

arrow(ax, 19.5, 73, 24.5, 73, "час", size=9.5)
arrow(ax, 43.5, 73, 49.5, 73, "воркер", size=9.5)
arrow(ax, 70.5, 73, 77.5, 73, "ок", size=9.5)

# Нижній ряд: Deleted, Failed, AwaitingState
box(ax, 15, 10, 20, 22, "Deleted\nВидалено вручну\nабо за строком", fc=GREY, size=10)
box(ax, 50, 10, 20, 22, "Failed\nВичерпано retry", fc=RED, size=10.5)
box(ax, 78, 10, 20, 22, "AwaitingState\nContinueJobWith()\nчекає батьківську", fc=BLUE, size=10)

# Стрілки переходів
arrow(ax, 60, 61.5, 60, 32.5)
ax.text(62, 47, "виняток після\nвсіх спроб", ha="left", va="center", fontsize=9)

arrow(ax, 50, 27, 36, 61.5, rad=0.18)
ax.text(39.5, 44, "рестарт із\nDashboard", ha="right", va="center", fontsize=9)

arrow(ax, 49.5, 18, 35.5, 18)
ax.text(42.5, 14, "очистити", ha="center", va="top", fontsize=9)

arrow(ax, 88, 32.5, 88, 61.5)
ax.text(90, 47, "розблокує\nнаступну", ha="left", va="center", fontsize=9)

save(fig, __file__)
