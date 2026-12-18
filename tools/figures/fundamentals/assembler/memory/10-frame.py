import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, RED, arrow, box, canvas, save

fig, ax = canvas(12, 5.8)
ax.text(28, 97, "Зміщення від RBP", ha="right", fontsize=13, fontweight="bold")
ax.text(52, 97, "Кадр функції", ha="center", fontsize=14, fontweight="bold")

cells = [(82, "[rbp + 16] і вище", "кадр коду, що викликав", GREY),
         (68, "[rbp + 8]", "адреса повернення", AMBER),
         (54, "[rbp]", "старе значення RBP", BLUE),
         (40, "[rbp - 8]", "sum", GREEN),
         (26, "[rbp - 16]", "diff", GREEN)]
for y, offset, text, color in cells:
    ax.text(28, y + 6, offset, ha="right", va="center", fontsize=13, fontfamily="DejaVu Sans Mono")
    box(ax, 32, y, 40, 12, text, fc=color, size=13)

ax.text(78, 74, "кладе call", va="center", fontsize=12.5)
ax.text(78, 60, "push rbp\nmov rbp, rsp  ← RBP тут", va="center", fontsize=12.5, fontfamily="DejaVu Sans Mono")
ax.text(78, 39, "sub rsp, 16\n2 змінні по 8 байтів", va="center", fontsize=12.5, fontfamily="DejaVu Sans Mono")
arrow(ax, 84, 27, 73.5, 31, color="#2563EB", lw=2)
ax.text(85, 25, "RSP", va="center", fontsize=13, color="#2563EB", fontweight="bold")
ax.text(52, 14, "нижче вершини: місце для наступних push і call", ha="center", fontsize=12, color="#475569")
ax.text(52, 6, "адреси зменшуються донизу", ha="center", fontsize=12, color="#475569")
save(fig, __file__)
