"""Схема 1: WebSocket Handshake (HTTP 101) та повнодуплексний обмін кадрами."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, arrow, box, canvas, save

fig, ax = canvas(11.5, 5.2)

box(ax, 2.5, 62, 18, 22, "Клієнт\n(Браузер)", fc=BLUE, ec=ACCENT, size=10.5, weight="bold")
box(ax, 79.5, 62, 18, 22, "ASP.NET Core\n(/ws)", fc=GREEN, ec="#16A34A", size=10.5, weight="bold")

# Фаза 1: HTTP Upgrade
ax.text(50, 93, "Фаза 1: HTTP Upgrade Handshake (один раз на старті)", ha="center", va="center",
        fontsize=11.5, fontweight="bold", color=INK)

arrow(ax, 21, 78, 79, 78, label="GET /ws  |  Upgrade: websocket, Sec-WebSocket-Key", size=9.0, color=ACCENT)
arrow(ax, 79, 67, 21, 67, label="HTTP/1.1 101 Switching Protocols  |  Sec-WebSocket-Accept", size=9.0, color="#16A34A")

# Розділювач
ax.plot([2, 98], [53, 53], color="#CBD5E1", lw=1.3, ls="--")

# Фаза 2: Full-Duplex
ax.text(50, 46, "Фаза 2: Повнодуплексний обмін (обидві сторони надсилають незалежно)", ha="center", va="center",
        fontsize=11.5, fontweight="bold", color="#166534")

box(ax, 2.5, 11, 18, 24, "Клієнт\nWebSocket\n(ws.send)", fc=BLUE, ec=ACCENT, size=9.8, weight="bold")
box(ax, 79.5, 11, 18, 24, "Сервер\nConnectionManager\n(BroadcastAsync)", fc=GREEN, ec="#16A34A", size=9.5, weight="bold")

arrow(ax, 21, 29, 79, 29, label="Текстовий фрейм: \"Привіт усім!\"", size=9.2, color=ACCENT)
arrow(ax, 79, 17, 21, 17, label="JSON broadcast + системні події + Ping/Pong (30 с)", size=9.2, color="#16A34A")

box(ax, 33, 3, 34, 7.5, "Одне відкрите TCP-з'єднання", fc=AMBER, ec="#D97706", size=9.2, weight="bold")

save(fig, __file__)
