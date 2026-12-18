import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save

# Значення векторів - з виводу boot/ivt.asm (QEMU 8.2, SeaBIOS)
fig, ax = canvas(12, 5.4)
ax.text(22, 97, "Пам'ять від адреси 0", ha="center", fontsize=14, fontweight="bold")
rows = [("0x000", "вектор 0: ділення", "F000:FF53"), ("0x004", "вектор 1: крок", "F000:FF53"),
        ("0x008", "вектор 2: NMI", None), ("...", "", None), ("0x020", "вектор 8: таймер (IRQ0)", "F000:FEA5"),
        ("0x024", "вектор 9: клавіатура (IRQ1)", "F000:E987"), ("...", "", None),
        ("0x040", "вектор 0x10: відео BIOS", "C000:5606"), ("...", "", None), ("0x3FC", "вектор 255", None)]
y = 85
for address, name, value in rows:
    color = BLUE if value else GREY
    ax.text(9, y + 3.6, address, ha="right", va="center", fontsize=12, fontfamily="DejaVu Sans Mono")
    text = name if not value else f"{name}"
    box(ax, 11, y, 33, 7.2, text, fc=color, size=11.5)
    if value:
        ax.text(46, y + 3.6, value, ha="left", va="center", fontsize=12, fontfamily="DejaVu Sans Mono")
    y -= 9

ax.text(79, 97, "Один запис: 4 байти", ha="center", fontsize=14, fontweight="bold")
box(ax, 62, 72, 16, 12, "зміщення\n2 байти", fc=GREEN, size=12.5)
box(ax, 79.5, 72, 16, 12, "сегмент\n2 байти", fc=AMBER, size=12.5)
ax.text(70, 68, "адреса n·4", ha="center", va="top", fontsize=12)
ax.text(87.5, 68, "адреса n·4 + 2", ha="center", va="top", fontsize=12)
box(ax, 62, 42, 33.5, 12, "адреса обробника =\nсегмент · 16 + зміщення", fc=GREY, size=12.5)
arrow(ax, 70, 61, 74, 55.5)
arrow(ax, 87.5, 61, 83, 55.5)
box(ax, 62, 14, 33.5, 16, "256 векторів · 4 байти\n= 1024 байти\n(0x000 - 0x3FF)", fc="white", size=12.5)
save(fig, __file__)
