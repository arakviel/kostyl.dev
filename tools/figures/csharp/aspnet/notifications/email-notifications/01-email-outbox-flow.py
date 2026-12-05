"""Схема надійної доставки листів: одна транзакція в БД -> фоновий воркер -> SMTP."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import AMBER, BLUE, GREEN, GREY, RED, arrow, box, canvas, save

fig, ax = canvas(12.5, 4.8)

# Верхній потік: HTTP запит -> БД -> 202
box(ax, 1, 70, 23, 20, "POST /notifications/email\nКлієнт чекає відповідь", fc=BLUE, size=10.5)
box(ax, 32, 68, 28, 24, "SQLite (одна транзакція)\nNotifications + Emails\nStatus = Pending", fc=AMBER, size=10.5, weight="bold")
box(ax, 68, 70, 21, 20, "202 Accepted\nLocation: /emails", fc=GREEN, size=10.5)

arrow(ax, 24.5, 80, 31.5, 80, "EF Core", size=10)
arrow(ax, 60.5, 80, 67.5, 80, "одразу", size=10)

# Нижній потік: фоновий воркер -> MailKit -> SMTP
box(ax, 32, 28, 28, 22, "EmailDeliveryService\nPeriodicTimer (1 с)\nбере Status == Pending", fc=GREY, size=10.5)
box(ax, 67, 28, 20, 22, "SmtpEmailSender\nMailKit 5.0\nSendAsync()", fc=BLUE, size=10.5)
box(ax, 92, 28, 7.5, 22, "SMTP\nсервер", fc=GREEN, size=10.5)

arrow(ax, 46, 67.5, 46, 50.5)
ax.text(47.5, 59, "читає чергу", ha="left", va="center", fontsize=10)
arrow(ax, 60.5, 39, 66.5, 39, "лист", size=10)
arrow(ax, 87.5, 39, 91.5, 39, "TLS", size=10)

# Гілки помилок знизу
box(ax, 32, 2, 29, 14, "4xx або мережа -> Pending\nNextAttemptAt (+3, 10, 30 с)", fc=AMBER, size=10)
box(ax, 67, 2, 29, 14, "5xx або ліміт спроб -> Failed\nручний розбір / алерт", fc=RED, size=10)

arrow(ax, 70, 27.5, 52, 16.5)
ax.text(56, 22, "тимчасова", ha="right", va="center", fontsize=9.5, color="#B45309",
        bbox=dict(fc="white", ec="none", pad=1.5))

arrow(ax, 80, 27.5, 81.5, 16.5)
ax.text(83, 22, "постійна", ha="left", va="center", fontsize=9.5, color="#DC2626",
        bbox=dict(fc="white", ec="none", pad=1.5))

save(fig, __file__)
