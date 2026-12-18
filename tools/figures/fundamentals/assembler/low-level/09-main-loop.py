import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, RED, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(12, 5.6)
ax.text(1, 97, "Головний цикл і обробник переривання", fontsize=14, fontweight="bold", va="center")
box(ax, 3, 56, 22, 22, "tick_flag = 1?", fc=AMBER, size=12.5)
box(ax, 38, 74, 28, 16, "так: робота\nticks, світлодіод, wdr", fc=GREEN, size=11.5)
box(ax, 38, 48, 28, 16, "ні: sleep\nядро спить", fc=GREY, size=11.5)
arrow(ax, 25.7, 71, 37.5, 80)
arrow(ax, 25.7, 63, 37.5, 56)
ax.plot([66.5, 74, 74, 14], [82, 82, 40, 40], color="#1E293B", lw=1.6)
ax.plot([66.5, 74], [56, 56], color="#1E293B", lw=1.6)
arrow(ax, 14, 40, 14, 55.2)
ax.text(32, 36.5, "повернутися до перевірки", fontsize=11, ha="center", va="center")
box(ax, 38, 4, 28, 16, "timer1_tick:\ntick_flag = 1; reti", fc=BLUE, size=11.5)
arrow(ax, 52, 20.8, 52, 47.2, color="#DC2626")
ax.text(54, 31, "переривання таймера", fontsize=11, color="#DC2626", va="center", ha="left")
ax.text(78, 62, "Обробник короткий\nі лише повідомляє про\nподію. Вся робота — у\nголовному циклі.", fontsize=11.5, va="center")
save(fig, __file__)
