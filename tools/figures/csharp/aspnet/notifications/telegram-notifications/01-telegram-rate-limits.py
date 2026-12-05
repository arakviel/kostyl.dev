"""Схема надсилання через Telegram Bot API та обробка кодів 200, 403 і 429."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import AMBER, BLUE, GREEN, GREY, RED, arrow, box, canvas, save

fig, ax = canvas(13.2, 5.1)

box(ax, 1, 58, 19, 24, "ASP.NET Core API\nPOST /notifications/\ntelegram/single", fc=BLUE, size=9.5)
box(ax, 27, 58, 21, 24, "Hangfire Worker\nSendMessageAsync\n[AutomaticRetry]", fc=GREY, size=9.5)
box(ax, 55, 58, 22, 24, "Telegram Bot API\nліміт 30 повід/с\nдо 1 чату: 1 повід/с", fc=AMBER, size=9.5, weight="bold")

arrow(ax, 20.5, 70, 26.5, 70, "Enqueue", size=9.5)
arrow(ax, 48.5, 70, 54.5, 70, "POST", size=9.5)

# Три результати відповіді
box(ax, 84, 70, 15, 18, "200 OK\nДоставлено", fc=GREEN, size=10)
box(ax, 84, 42, 15, 22, "403 Forbidden\nВимкнути чат\nБез retry", fc=GREY, size=9.5)
box(ax, 84, 14, 15, 22, "429 Rate Limit\nПауза retry_after\n+ Hangfire retry", fc=RED, size=9.5)

arrow(ax, 77.5, 76, 83.5, 78)
arrow(ax, 77.5, 67, 83.5, 53)
arrow(ax, 77.5, 59, 83.5, 25)

# Повернення 429 до Hangfire по нижній дузі
arrow(ax, 83.5, 20, 37.5, 57.5, rad=-0.30, color="#DC2626")
ax.text(53, 8, "throw -> повтор через DelaysInSeconds", ha="center", va="center", fontsize=9.5,
        color="#DC2626", bbox=dict(fc="white", ec="none", pad=1.5))

save(fig, __file__)
