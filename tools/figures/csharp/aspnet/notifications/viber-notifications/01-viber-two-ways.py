import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, plt, save  # noqa: E402,F401

fig, ax = canvas(12, 6)
ax.text(1, 96, "Business Messages: пишемо на номер телефону", fontsize=15, fontweight="bold")
box(ax, 1, 68, 17, 18, "Застосунок\nзнає номер", BLUE)
box(ax, 28, 68, 24, 18, "Агрегатор\n(TurboSMS, AlphaSMS)", AMBER)
box(ax, 62, 68, 14, 18, "Viber", GREEN)
box(ax, 85, 68, 14, 18, "Телефон", GREY)
arrow(ax, 19, 77, 27, 77)
arrow(ax, 53, 77, 61, 77)
arrow(ax, 77, 77, 84, 77)
ax.text(68, 51, "немає Viber або не доставлено → SMS", fontsize=12, ha="center")
arrow(ax, 45, 67, 92, 66.5, rad=0.16, ls="--")
ax.text(1, 42, "Bot API: пишемо підписникові бота", fontsize=15, fontweight="bold")
box(ax, 1, 8, 17, 22, "Застосунок\nзнає\nviberUserId", BLUE)
box(ax, 39, 8, 24, 22, "Viber Bot API\nchatapi.viber.com", GREEN)
box(ax, 85, 8, 14, 22, "Телефон", GREY)
arrow(ax, 19, 19, 38, 19, "send_message")
arrow(ax, 64, 19, 84, 19)
ax.text(50, 1, "Спершу користувач сам відкриває чат і пише боту: без цього id невідомий", fontsize=12, ha="center")
save(fig, __file__)
