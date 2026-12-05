"""Схема 2: NotificationBroadcaster на базі Channel<T> для кількох вкладок користувача."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, arrow, box, canvas, save

fig, ax = canvas(11.5, 5.4)

# Ліворуч: створення нотифікації
box(ax, 2.5, 42, 19.5, 22, "POST /notifications\n1. Зберегти в SQLite\n2. Broadcast(userId)",
    fc=BLUE, ec=ACCENT, size=9.2, weight="bold")

arrow(ax, 22.5, 53, 28.5, 53, color=ACCENT, lw=1.6)

# Центр: NotificationBroadcaster
ax.text(43.5, 86, "NotificationBroadcaster (Singleton)", ha="center", va="center",
        fontsize=11, fontweight="bold", color=INK)
box(ax, 29, 22, 29, 58, "", fc="#F8FAFC", ec="#64748B", lw=1.3)

ax.text(43.5, 73, "_userChannels[userId = 1]", ha="center", va="center",
        fontsize=9.2, fontfamily="DejaVu Sans Mono", fontweight="bold", color=INK)

box(ax, 31, 51, 25, 15, "Channel #1 (Bounded 100)\nFullMode: DropOldest", fc=AMBER, ec="#D97706", size=8.6, weight="bold")
box(ax, 31, 28, 25, 15, "Channel #2 (Bounded 100)\nFullMode: DropOldest", fc=AMBER, ec="#D97706", size=8.6, weight="bold")

# Праворуч: два SSE-стріми (дві вкладки браузера)
arrow(ax, 56.5, 58.5, 71.5, 64, label="ReadAllAsync()", size=8.2, color="#16A34A")
arrow(ax, 56.5, 35.5, 71.5, 31, label="ReadAllAsync()", size=8.2, color="#16A34A")

box(ax, 72, 55, 25.5, 19, "GET /stream (вкладка 1)\nEventSource\ntext/event-stream", fc=GREEN, ec="#16A34A", size=8.8, weight="bold")
box(ax, 72, 22, 25.5, 19, "GET /stream (вкладка 2)\nEventSource\ntext/event-stream", fc=GREEN, ec="#16A34A", size=8.8, weight="bold")

ax.text(50, 9, "Один користувач може мати кілька відкритих вкладок — кожна отримує копію події через власний Channel<T>",
        ha="center", va="center", fontsize=9.2, color="#475569", fontweight="bold")

save(fig, __file__)
