import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, RED, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(12, 6.8)
ax.text(1, 99, "Карта пам'яті, яку віддав BIOS у QEMU (int 0x15, EAX = 0xE820)", fontsize=14, fontweight="bold", va="center")
rows = [
    (80, "0x00000000", "вільна (type 1), 0x9FC00 байтів: вектори, дані BIOS,\nнаші етапи на 0x7C00 – 0x81FF", GREEN, "type 1"),
    (67, "0x0009FC00", "зарезервована, 0x400 байтів", RED, "type 2"),
    (54, "0x000A0000", "поза картою: відеопам'ять (текст VGA — 0xB8000), ПЗП розширень", GREY, "немає запису"),
    (41, "0x000F0000", "зарезервована, 0x10000 байтів: ПЗП BIOS", RED, "type 2"),
    (28, "0x00100000", "вільна, 0x7EE0000 байтів", GREEN, "type 1"),
    (15, "0x07FE0000", "зарезервована, 0x20000 байтів", RED, "type 2"),
    (2, "0xFFFC0000", "зарезервована, 0x40000 байтів: під межею 4 ГіБ", RED, "type 2"),
]
for y, addr, text, color, note in rows:
    ax.text(1, y + 5, addr, fontsize=12.5, fontfamily="DejaVu Sans Mono", va="center", fontweight="bold")
    box(ax, 17, y, 62, 10, text, fc=color, size=11.5, ls="--" if color == GREY else "-")
    ax.text(81, y + 5, note, fontsize=11.5, va="center")
save(fig, __file__)
