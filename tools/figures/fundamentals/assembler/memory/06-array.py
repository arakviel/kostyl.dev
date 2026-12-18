import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, arrow, box, canvas, save

fig, ax = canvas(12, 3.9)
ax.text(1, 93, "numbers  DWORD 10, 20, 30, 40, 50", fontsize=14, fontfamily="DejaVu Sans Mono")
x = 12
for i, value in enumerate([10, 20, 30, 40, 50]):
    box(ax, x, 52, 15, 18, str(value), fc=AMBER if i == 2 else BLUE, mono=True, size=17)
    ax.text(x + 7.5, 76, f"[{i}]", ha="center", fontsize=13, fontfamily="DejaVu Sans Mono")
    ax.text(x + 7.5, 43, f"+{i * 4}", ha="center", fontsize=13, fontfamily="DejaVu Sans Mono")
    x += 17
ax.text(1, 61, "r8 →", fontsize=14, fontfamily="DejaVu Sans Mono", va="center")
ax.text(1, 76, "індекс", fontsize=12, va="center")
ax.text(1, 43, "байти", fontsize=12, va="center")
arrow(ax, 53.5, 28, 53.5, 39)
box(ax, 6, 6, 92, 18, "адреса [2] = r8 + 2 · 4        mov eax, [r8 + rcx*4],  rcx = 2", fc=GREY, mono=True, size=13)
save(fig, __file__)
