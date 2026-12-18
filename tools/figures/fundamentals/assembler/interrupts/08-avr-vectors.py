import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save

fig, ax = canvas(11.5, 5.4)
ax.text(34, 97, "Початок пам'яті програм ATmega328P", ha="center", fontsize=14, fontweight="bold")
rows = [("0x0000", "RESET: старт і скидання", AMBER), ("0x0002", "INT0: вивід PD2", BLUE),
        ("0x0004", "INT1: вивід PD3", BLUE), ("...", "зміна стану виводів, watchdog", GREY),
        ("0x0020", "переповнення таймера 0", BLUE), ("...", "таймери, SPI, UART, ADC ...", GREY),
        ("0x0032", "останній, 26-й вектор", GREY), ("0x0034", "тут починається ваш код", GREEN)]
y = 83
for address, name, color in rows:
    ax.text(12, y + 4, address, ha="right", va="center", fontsize=12.5, fontfamily="DejaVu Sans Mono")
    box(ax, 14, y, 44, 8, name, fc=color, size=12.5)
    y -= 10.6
arrow(ax, 66, 85, 66, 20)
ax.text(68.5, 53, "пріоритет:\nщо менша адреса,\nто вищий", fontsize=12.5, va="center")
ax.text(84, 88, "у кожному векторі\n2 слова: місце для\nrjmp або jmp", fontsize=12, va="center", ha="center",
        bbox=dict(fc="white", ec=INK, boxstyle="round,pad=0.5"))
save(fig, __file__)
