"""Схема 1: Двосторонній RPC через типізований Hub<IChatClient> та вибір транспорту."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, arrow, box, canvas, save

fig, ax = canvas(11.5, 5.2)

box(ax, 2.5, 56, 23, 28, "Клієнт A (JS / .NET)\ninvoke(\n'SendMessageToRoom')", fc=BLUE, ec=ACCENT, size=9.0, weight="bold")
box(ax, 38, 48, 24, 38, "ChatHub : Hub<IChatClient>\n\nOnConnectedAsync()\nJoinRoom() / LeaveRoom()\nClients.Group('tech')", fc=AMBER, ec="#D97706", size=9.0, weight="bold")

box(ax, 74, 70, 23.5, 18, "Клієнт B (кімната tech)\non('ReceiveMessage')", fc=GREEN, ec="#16A34A", size=9.0, weight="bold")
box(ax, 74, 46, 23.5, 18, "Клієнт C (кімната tech)\non('ReceiveMessage')", fc=GREEN, ec="#16A34A", size=9.0, weight="bold")

arrow(ax, 26, 70, 37.5, 70, label="RPC -> Hub", size=9, color=ACCENT)
arrow(ax, 62.5, 76, 73.5, 79, color="#16A34A")
arrow(ax, 62.5, 61, 73.5, 55, color="#16A34A")

# Нижній блок: автоматичний вибір транспорту (/negotiate)
ax.plot([2, 98], [38, 38], color="#CBD5E1", lw=1.2, ls="--")
ax.text(50, 31, "Автоматичний вибір транспорту (POST /hub/chat/negotiate):", ha="center", va="center",
        fontsize=10.5, fontweight="bold", color=INK)

box(ax, 5, 10, 25, 14, "1. WebSockets\n(пріоритет, full-duplex)", fc=GREEN, ec="#16A34A", size=9.0, weight="bold")
arrow(ax, 30.5, 17, 37.5, 17, label="fallback", size=8.2, color="#64748B")
box(ax, 38, 10, 25, 14, "2. Server-Sent Events\n(HTTP stream)", fc=BLUE, ec=ACCENT, size=9.0, weight="bold")
arrow(ax, 63.5, 17, 70.5, 17, label="fallback", size=8.2, color="#64748B")
box(ax, 71, 10, 24.5, 14, "3. Long Polling\n(універсальний HTTP)", fc=GREY, size=9.0, weight="bold")

save(fig, __file__)
