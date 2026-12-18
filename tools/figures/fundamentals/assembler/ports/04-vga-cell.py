import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(11, 4.6)

ax.text(50, 95, "mov word [es:6], 0x1F00 | 'O'", ha="center", fontsize=15, family="DejaVu Sans Mono")

box(ax, 22, 68, 27, 14, "0x1F\nатрибут (колір)", fc=BLUE, size=13)
box(ax, 51, 68, 27, 14, "0x4F\nкод символу 'O'", fc=GREEN, size=13)
ax.text(20, 75, "слово 0x1F4F:", ha="right", va="center", fontsize=13)

# у пам'яті молодший байт першим
ax.text(20, 45, "у пам'яті:", ha="right", va="center", fontsize=13)
box(ax, 22, 38, 27, 14, "0x4F", fc=GREEN, mono=True, size=15)
box(ax, 51, 38, 27, 14, "0x1F", fc=BLUE, mono=True, size=15)
ax.text(35.5, 31, "0xB8006", ha="center", fontsize=12, family="DejaVu Sans Mono")
ax.text(64.5, 31, "0xB8007", ha="center", fontsize=12, family="DejaVu Sans Mono")
arrow(ax, 64.5, 67, 35.5, 53.5)
arrow(ax, 35.5, 67, 64.5, 53.5)

box(ax, 22, 6, 27, 13, "0x1 — колір тла:\nсиній", fc=AMBER, size=12)
box(ax, 51, 6, 27, 13, "0xF — колір літери:\nбілий", fc=GREY, size=12)
ax.text(20, 12.5, "атрибут 0x1F:", ha="right", va="center", fontsize=13)

save(fig, __file__)
