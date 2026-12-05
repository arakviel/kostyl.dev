"""Схема 2: Масштабування SignalR на кілька серверів через Redis Backplane."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save

fig, ax = canvas(11.5, 5.2)

box(ax, 37.5, 76, 25, 16, "Load Balancer\n(розподіляє трафік)", fc=GREY, size=9.5, weight="bold")

arrow(ax, 42, 75.5, 25, 62, color=INK)
arrow(ax, 58, 75.5, 75, 62, color=INK)

box(ax, 8, 42, 29, 19, "ASP.NET Сервер A\n(з'єднання Клієнта 1)", fc=BLUE, ec=ACCENT, size=9.2, weight="bold")
box(ax, 63, 42, 29, 19, "ASP.NET Сервер B\n(з'єднання Клієнта 2)", fc=GREEN, ec="#16A34A", size=9.2, weight="bold")

# Клієнти знизу-збоку
box(ax, 8, 12, 29, 16, "Клієнт 1\nнадсилає повідомлення", fc=BLUE, ec=ACCENT, size=9.2, weight="bold")
box(ax, 63, 12, 29, 16, "Клієнт 2\nотримує повідомлення", fc=GREEN, ec="#16A34A", size=9.2, weight="bold")

arrow(ax, 22.5, 28.5, 22.5, 41.5, color=ACCENT)
arrow(ax, 77.5, 41.5, 77.5, 28.5, color="#16A34A")

# Redis Backplane посередині
box(ax, 40, 12, 20, 22, "Redis Backplane\n(Pub/Sub)\nAddStackExchangeRedis", fc=RED, ec="#DC2626", size=8.8, weight="bold")

arrow(ax, 35, 41.5, 44, 34.5, color="#DC2626")
ax.text(42.5, 38.5, "Publish", ha="left", va="center", fontsize=8.8, color="#DC2626", fontweight="bold")
arrow(ax, 56, 34.5, 65, 41.5, color="#16A34A")
ax.text(57.5, 38.5, "Broadcast", ha="right", va="center", fontsize=8.8, color="#16A34A", fontweight="bold")

save(fig, __file__)
