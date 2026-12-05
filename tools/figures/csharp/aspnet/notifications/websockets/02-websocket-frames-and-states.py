"""Схема 2: Збирання WebSocket-фреймів у MemoryStream та життєвий цикл станів."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save

fig, ax = canvas(11.5, 5.4)

# Ліва частина: збирання фреймів у ReceiveLoop
ax.text(25, 93, "Збирання повідомлення з фреймів (ReceiveLoop)", ha="center", va="center",
        fontsize=11.5, fontweight="bold", color=INK)

box(ax, 3, 71, 20, 14, "Фрейм 1 (4 КБ)\nEndOfMessage = false", fc=AMBER, ec="#D97706", size=8.8, weight="bold")
box(ax, 3, 51, 20, 14, "Фрейм 2 (1.5 КБ)\nEndOfMessage = true", fc=GREEN, ec="#16A34A", size=8.8, weight="bold")

arrow(ax, 23.5, 78, 30.5, 68, color="#D97706", lw=1.4)
arrow(ax, 23.5, 58, 30.5, 62, color="#16A34A", lw=1.4)

box(ax, 31, 55, 17, 20, "MemoryStream\n(ліміт 64 КБ)", fc=BLUE, ec=ACCENT, size=9.2, weight="bold")
arrow(ax, 39.5, 54.5, 39.5, 42, color=ACCENT)
box(ax, 27, 24, 25, 17, "UTF-8 рядок -> ChatMessage\n-> BroadcastAsync()", fc=GREEN, ec="#16A34A", size=9.0, weight="bold")

# Вертикальний розділювач
ax.plot([55, 55], [8, 96], color="#CBD5E1", lw=1.3, ls="--")

# Права частина: стани WebSocket
ax.text(77.5, 93, "Стани WebSocket-з'єднання", ha="center", va="center",
        fontsize=11.5, fontweight="bold", color=INK)

box(ax, 66, 73, 23, 12, "Connecting\n(HTTP Upgrade)", fc=GREY, size=9.2, weight="bold")
arrow(ax, 77.5, 72.5, 77.5, 62, color="#16A34A")
ax.text(79.2, 67.2, "101 OK", ha="left", va="center", fontsize=8.8, color="#16A34A", fontweight="bold")

box(ax, 66, 49, 23, 12, "Open\n(обмін фреймами)", fc=GREEN, ec="#16A34A", size=9.2, weight="bold")
arrow(ax, 77.5, 48.5, 77.5, 38, color="#D97706")
ax.text(79.2, 43.2, "Close-фрейм", ha="left", va="center", fontsize=8.8, color="#D97706", fontweight="bold")

box(ax, 66, 25, 23, 12, "CloseReceived / Sent\n(закриття handshake)", fc=AMBER, ec="#D97706", size=8.8, weight="bold")
arrow(ax, 77.5, 24.5, 77.5, 15.5, color="#DC2626")

box(ax, 66, 4, 23, 11, "Closed\n(з'єднання завершено)", fc=RED, ec="#DC2626", size=9.2, weight="bold")

save(fig, __file__)
