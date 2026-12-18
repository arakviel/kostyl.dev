"""mov читає значення з пам'яті, lea обчислює лише адресу."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, arrow, box, canvas, plt, save

fig, ax = canvas(10, 3.6)
ax.text(50, 93, "пам'ять", ha="center", va="center", fontsize=12, fontweight="bold")
box(ax, 30, 54, 40, 26, "total: 5000000000", fc=GREY, mono=True, size=13)
box(ax, 2, 6, 40, 20, "rax = 5000000000", fc=GREEN, mono=True, size=13)
box(ax, 58, 6, 40, 20, "rax = адреса total", fc=BLUE, mono=True, size=13)
arrow(ax, 34, 52, 22, 28)
arrow(ax, 66, 52, 78, 28)
ax.text(12, 46, "mov rax, [total]\nчитає вміст", ha="center", va="center", fontsize=11, fontfamily="DejaVu Sans Mono")
ax.text(88, 46, "lea rax, [total]\nбере адресу", ha="center", va="center", fontsize=11, fontfamily="DejaVu Sans Mono")
save(fig, __file__)
plt.close(fig)
