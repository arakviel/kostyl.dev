"""Мультиканальна диспетчеризація: ChannelDispatcher, Priority та INotificationChannel."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import AMBER, BLUE, GREEN, GREY, arrow, box, canvas, save

fig, ax = canvas(13.2, 4.9)

box(ax, 1, 35, 25, 28, "ChannelDispatcher\nStrategy + Priority\nIEnumerable<\nINotificationChannel>", fc=AMBER, size=9.5, weight="bold")

# Гілки пріоритетів
box(ax, 33, 70, 27, 18, "Critical (оплата, OTP)\nSMS + Telegram + Email", fc=BLUE, size=9.5)
box(ax, 33, 42, 27, 18, "Normal (події в системі)\nперший: Telegram / Push / Email", fc=GREY, size=9.5)
box(ax, 33, 14, 27, 18, "Low (дайджести)\nтільки Email", fc=GREY, size=9.5)

arrow(ax, 26.5, 56, 32.5, 79)
arrow(ax, 26.5, 49, 32.5, 51)
arrow(ax, 26.5, 42, 32.5, 23)

# Конкретні канали
box(ax, 70, 74, 28, 14, "TelegramChannel (Bot API)", fc=GREEN, size=9.5)
box(ax, 70, 54, 28, 14, "EmailChannel (SMTP / MailKit)", fc=GREEN, size=9.5)
box(ax, 70, 34, 28, 14, "PushChannel (Web Push)", fc=GREEN, size=9.5)
box(ax, 70, 14, 28, 14, "SmsChannel (SMS-шлюз)", fc=GREEN, size=9.5)

arrow(ax, 60.5, 81, 69.5, 81)
arrow(ax, 60.5, 76, 69.5, 22)
arrow(ax, 60.5, 53, 69.5, 61)
arrow(ax, 60.5, 48, 69.5, 41)
arrow(ax, 60.5, 23, 69.5, 58)

save(fig, __file__)
