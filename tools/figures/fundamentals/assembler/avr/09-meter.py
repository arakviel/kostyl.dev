"""Шлях сигналу в програмі meter.asm."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import *  # noqa: F403

fig, ax = canvas(12, 4.2)
box(ax, 2, 40, 16, 22, "потенціометр\n0…5 В", fc=GREY)
box(ax, 27, 40, 17, 22, "АЦП, канал 0\n10 бітів", fc=BLUE)
box(ax, 55, 68, 18, 22, "OCR0A =\nрезультат / 4", fc=AMBER, size=12)
box(ax, 81, 68, 17, 22, "ШІМ на PD6\nсвітлодіод", fc=GREEN)
box(ax, 55, 12, 18, 22, "число\n→ 4 цифри", fc=AMBER)
box(ax, 81, 12, 17, 22, "USART\nтермінал", fc=GREEN)
arrow(ax, 18.8, 51, 26.2, 51)
ax.text(22.5, 56, "A0", ha="center", fontsize=12, fontfamily="DejaVu Sans Mono")
arrow(ax, 44.8, 56, 54.2, 77)
arrow(ax, 44.8, 46, 54.2, 25)
arrow(ax, 73.8, 79, 80.2, 79)
arrow(ax, 73.8, 23, 80.2, 23)
ax.text(36, 30, "2,5 В → 511", ha="center", fontsize=12)
ax.text(77, 61, "511 → 127 → 50 %", ha="center", fontsize=12)
ax.text(77, 5, "0511", ha="center", fontsize=12, fontfamily="DejaVu Sans Mono")
save(fig, __file__)
