import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, plt, save  # noqa: E402,F401

fig, ax = canvas(12, 5.6)
ax.text(1, 96, "Відправлення", fontsize=15, fontweight="bold")
box(ax, 1, 68, 18, 18, "Ваш застосунок\nPOST /sms", BLUE)
box(ax, 27, 68, 18, 18, "Черга в SQLite\nPending", AMBER)
box(ax, 53, 68, 20, 18, "SmsDeliveryService\nфоновий сервіс", BLUE)
box(ax, 81, 68, 18, 18, "Провайдер\nHTTP API", GREEN)
arrow(ax, 20, 77, 26, 77)
arrow(ax, 46, 77, 52, 77)
arrow(ax, 74, 77, 80, 77)
box(ax, 81, 37, 18, 14, "Мобільний\nоператор", GREY)
box(ax, 53, 37, 20, 14, "Телефон\nотримувача", GREY)
arrow(ax, 90, 67, 90, 53)
arrow(ax, 80, 44, 75, 44)
ax.text(1, 27, "Звіт про доставку (секунди або години потому)", fontsize=15, fontweight="bold")
box(ax, 81, 4, 18, 16, "Провайдер\nDelivered /\nUndelivered", GREEN)
box(ax, 42, 4, 26, 16, "POST /webhooks/…\nперевірка підпису", BLUE)
box(ax, 1, 4, 30, 16, "Той самий запис у черзі\nSent → Delivered / Failed", AMBER)
arrow(ax, 80, 12, 69.5, 12)
arrow(ax, 41, 12, 32.5, 12)
save(fig, __file__)
