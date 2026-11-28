"""Схема 8: Проблема кількох інстансів (in-memory) vs централізований Redis + Lua."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save

fig, ax = canvas(11, 5.4)

# Верхня половина: in-memory у 3 інстансах
ax.text(2, 93, "In-memory на 3 серверах: ліміт 100/хв перетворюється на 300/хв",
        fontsize=12, fontweight="bold", color="#DC2626")

box(ax, 2, 65, 16, 18, "Клієнт\n300 запитів", fc=GREY, size=10.5, weight="bold")
arrow(ax, 18.5, 74, 24.5, 74)
box(ax, 25, 65, 15, 18, "Load\nBalancer", fc=BLUE, ec=ACCENT, size=10.5, weight="bold")

for idx, y in enumerate([78, 66, 54], start=1):
    arrow(ax, 40.5, 74, 48.5, y + 4.5)
    box(ax, 49, y, 25, 9.5, f"Instance {idx}: 100 / 100 (RAM)", fc=AMBER, ec="#D97706", size=10)

box(ax, 78, 62, 20, 20, "Пройшло 300\nзамість 100!\n(3x ліміту)", fc=RED, ec="#DC2626", size=11, weight="bold")
arrow(ax, 74.5, 71, 77.5, 71, color="#DC2626")

# Розділювач
ax.plot([2, 98], [48, 48], color="#CBD5E1", lw=1.2, ls="--")

# Нижня половина: спільний Redis + Lua
ax.text(2, 41, "Централізований Redis + Lua-скрипт: один атомарний лічильник",
        fontsize=12, fontweight="bold", color="#16A34A")

box(ax, 2, 13, 16, 18, "Клієнт\n300 запитів", fc=GREY, size=10.5, weight="bold")
arrow(ax, 18.5, 22, 24.5, 22)
box(ax, 25, 13, 15, 18, "Load\nBalancer", fc=BLUE, ec=ACCENT, size=10.5, weight="bold")

for idx, y in enumerate([27, 15, 3], start=1):
    arrow(ax, 40.5, 22, 48.5, y + 4.5)
    box(ax, 49, y, 18, 9.5, f"Instance {idx}", fc=BLUE, ec=ACCENT, size=10)
    arrow(ax, 67.5, y + 4.5, 74.5, 20, color="#16A34A")

box(ax, 75, 8, 23, 25, "Redis (Lua)\nINCR + EXPIRE\n100 / 100\n101..300 -> 429", fc=GREEN, ec="#16A34A", size=10.5, weight="bold")

save(fig, __file__)
