"""Схема 7: Спільний лічильник vs Partitioned Rate Limiting (ізоляція клієнтів)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save

fig, ax = canvas(11, 5.2)

# Ліва половина: один спільний лічильник
ax.text(23, 93, "Без партицій (спільний лічильник)", ha="center",
        fontsize=12.5, fontweight="bold", color="#DC2626")

box(ax, 2, 68, 17, 15, "Клієнт A (бот)\n100 запитів", fc=RED, ec="#DC2626", size=10.5, weight="bold")
box(ax, 2, 34, 17, 15, "Клієнт B\n1 запит", fc=BLUE, ec=ACCENT, size=10.5)

arrow(ax, 19.5, 74, 27, 62, color="#DC2626")
arrow(ax, 19.5, 42, 27, 54, color=ACCENT)

box(ax, 27.5, 47, 18, 22, "Один лічильник\n100 / 100\n(повний!)", fc=AMBER, ec="#D97706", size=10.5, weight="bold")
box(ax, 10, 10, 34, 14, "Клієнт B отримує 429\nчерез чужий трафік!", fc=RED, ec="#DC2626", size=11, weight="bold")
arrow(ax, 36.5, 46.5, 32, 24.5, color="#DC2626")

# Вертикальний розділювач
ax.plot([49, 49], [6, 96], color="#CBD5E1", lw=1.4, ls="--")

# Права половина: Partitioned Rate Limiting
ax.text(75, 93, "Partitioned Rate Limiting (окремі лічильники)", ha="center",
        fontsize=12.5, fontweight="bold", color="#16A34A")

box(ax, 53, 69, 17, 15, "Клієнт A (бот)\nIP 198.51.100.7", fc=RED, ec="#DC2626", size=10)
arrow(ax, 70.5, 76.5, 75, 76.5, color="#DC2626")
box(ax, 75.5, 69, 23, 15, "ip:198.51.100.7\n10 / 10 -> 429", fc=RED, ec="#DC2626", mono=True, size=9.8, weight="bold")

box(ax, 53, 44, 17, 15, "Клієнт B\nX-Api-Key (Pro)", fc=BLUE, ec=ACCENT, size=10)
arrow(ax, 70.5, 51.5, 75, 51.5, color="#16A34A")
box(ax, 75.5, 44, 23, 15, "apikey:2\n1 / 15 -> 200 OK", fc=GREEN, ec="#16A34A", mono=True, size=9.8, weight="bold")

box(ax, 53, 19, 17, 15, "Клієнт C\nEnterprise", fc=BLUE, ec=ACCENT, size=10)
arrow(ax, 70.5, 26.5, 75, 26.5, color="#16A34A")
box(ax, 75.5, 19, 23, 15, "GetNoLimiter()\nбез обмежень", fc=GREEN, ec="#16A34A", mono=True, size=9.8, weight="bold")

save(fig, __file__)
