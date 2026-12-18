"""Мікропроцесорна система та мікроконтролер."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import *  # noqa: F403

fig, ax = canvas(12, 5.2)
ax.text(24, 96, "Комп'ютер на мікропроцесорі", ha="center", fontsize=15, weight="bold")
box(ax, 14, 66, 20, 20, "процесор\n(ядра, кеш)", fc=BLUE)
ax.plot([24, 24], [65, 52], color=INK, lw=2.2)
ax.plot([1.5, 46.5], [52, 52], color=INK, lw=2.2)
ax.plot([24, 24], [52, 17], color=INK, lw=2.2)
ax.text(27, 55.5, "шини плати", ha="left", fontsize=11.5)
for x, y, t in [(1, 29, "RAM\n(модулі)"), (27, 29, "SSD\n(накопичувач)"), (1, 6, "контролери\nв чипсеті"),
                (27, 6, "мережа, відео,\nUSB")]:
    box(ax, x, y, 20, 17, t, fc=GREY)
    edge = x + 20.6 if x < 24 else x - 0.6
    ax.plot([24, edge], [y + 8.5, y + 8.5], color=INK, lw=2.2)
ax.plot([50, 50], [3, 98], color="#94A3B8", lw=1.2, ls=(0, (4, 4)))

ax.text(76, 96, "Мікроконтролер ATmega328P", ha="center", fontsize=15, weight="bold")
box(ax, 55, 5, 43, 83, "", fc="#F8FAFC")
box(ax, 58, 68, 17, 15, "ядро AVR\n16 МГц", fc=BLUE)
box(ax, 79, 68, 16, 15, "Flash\n32 КіБ", fc=AMBER)
box(ax, 58, 48, 17, 15, "SRAM\n2 КіБ", fc=GREEN)
box(ax, 79, 48, 16, 15, "EEPROM\n1 КіБ", fc=AMBER)
box(ax, 58, 28, 17, 15, "порти\nB, C, D", fc=GREY)
box(ax, 79, 28, 16, 15, "таймери\n0, 1, 2", fc=GREY)
box(ax, 58, 9, 17, 14, "АЦП", fc=GREY)
box(ax, 79, 9, 16, 14, "USART,\nSPI, TWI", fc=GREY)
ax.text(76.5, 0, "усе в одному корпусі з 28 виводами (DIP)", ha="center", fontsize=12)
save(fig, __file__)
