import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, plt, save  # noqa: E402,F401

fig, ax = canvas(12, 4.2)
box(ax, 1, 56, 18, 20, "Pending\nчекає в черзі", AMBER)
box(ax, 39, 56, 22, 20, "Sent\nпровайдер прийняв", BLUE)
box(ax, 81, 56, 18, 20, "Delivered\nна телефоні", GREEN)
box(ax, 37, 8, 26, 18, "Failed\nбільше не повторюємо", RED)
arrow(ax, 20, 66, 38, 66, "відповідь API: успіх")
arrow(ax, 62, 66, 80, 66, "звіт: доставлено")
arrow(ax, 50, 55, 50, 28)
ax.text(52, 41, "звіт: не доставлено", fontsize=11)
arrow(ax, 14, 55, 36, 20, rad=0.15)
ax.text(1, 34, "постійна помилка\nабо скінчилися\nповтори", fontsize=11)
arrow(ax, 5, 77, 15, 77, rad=-1.3)
ax.text(1, 101, "тимчасовий збій: наступна спроба пізніше", fontsize=11)
save(fig, __file__)
