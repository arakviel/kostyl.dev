"""Ієрархія пам'яті: що ближче до процесора, те швидше й менше."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, RED, arrow, box, canvas, plt, save

fig, ax = canvas(10, 5)
levels = [
    ("регістри", "сотні байтів", "частки нс", GREEN),
    ("кеш L1, L2, L3", "КБ — десятки МБ", "1–40 нс", BLUE),
    ("оперативна пам'ять (RAM)", "гігабайти", "близько 100 нс", AMBER),
    ("SSD", "сотні ГБ — ТБ", "десятки–сотні мкс", GREY),
    ("жорсткий диск (HDD)", "терабайти", "мілісекунди", RED),
]
ax.text(64, 95, "обсяг", ha="center", fontsize=12, fontweight="bold")
ax.text(87, 95, "час доступу", ha="center", fontsize=12, fontweight="bold")
for i, (name, size, time, color) in enumerate(levels):
    width = 22 + i * 4.5
    y = 76 - i * 17.5
    box(ax, 26 - width / 2 + 3, y, width, 13, name, fc=color, size=12)
    ax.text(64, y + 6.5, size, ha="center", va="center", fontsize=12)
    ax.text(87, y + 6.5, time, ha="center", va="center", fontsize=12)
arrow(ax, 1.5, 82, 1.5, 8)
ax.text(1.5, 92, "ближче до процесора", ha="left", va="center", fontsize=10)
save(fig, __file__)
plt.close(fig)
