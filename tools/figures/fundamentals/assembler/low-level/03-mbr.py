import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, RED, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(12, 4.6)
ax.text(1, 94, "Завантажувальний сектор: 512 байтів", fontsize=14, fontweight="bold", va="center")
box(ax, 1, 56, 61, 22, "Код завантажувача\nзміщення 0 – 445", fc=BLUE, size=13)
box(ax, 63, 56, 28, 22, "Таблиця розділів\n446 – 509", fc=AMBER, size=13)
box(ax, 92, 56, 7, 22, "55 AA", fc=GREEN, size=12, mono=True)
ax.text(30, 50, "446 байтів", ha="center", fontsize=11.5)
ax.text(77, 50, "4 записи по 16 байтів", ha="center", fontsize=11.5)
ax.text(95.5, 50, "підпис", ha="center", fontsize=11.5)

ax.text(1, 36, "Запис розділу (16 байтів)", fontsize=12.5, fontweight="bold", va="center")
parts = [("0", "прапорець\nактивності", 11), ("1–3", "початок\n(CHS)", 11), ("4", "тип", 7),
         ("5–7", "кінець\n(CHS)", 11), ("8–11", "початковий\nсектор (LBA)", 18), ("12–15", "кількість\nсекторів", 18)]
x = 1
for offset, name, w in parts:
    box(ax, x, 6, w, 20, name, fc=GREY, size=11)
    ax.text(x + w / 2, 29.5, offset, ha="center", fontsize=11.5, fontfamily="DejaVu Sans Mono")
    x += w + 1.2
save(fig, __file__)
