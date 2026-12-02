"""stdin як pipe: stdout однієї програми з'єднано зі stdin іншої (stdin-filter.cs)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from matplotlib.patches import FancyArrowPatch  # noqa: E402

from _style import AMBER, BLUE, GREEN, GREY, INK, box, canvas, save  # noqa: E402

MUTED = "#475569"
fig, ax = canvas(15, 4.6)
box(ax, 2, 50, 26, 22, "printf 'мама мила\\nа тато ні\\n'", fc=GREY, mono=True, size=11)
box(ax, 66, 50, 32, 22, "dotnet run stdin-filter.cs\nIsInputRedirected = true", fc=BLUE, mono=True, size=11)
ax.add_patch(FancyArrowPatch((28.5, 61), (65.5, 61), arrowstyle="-|>", mutation_scale=18, lw=2.2, color="#D97706"))
ax.text(47, 66, "stdout → | → stdin", ha="center", fontsize=13, color="#B45309", fontfamily="DejaVu Sans Mono")
ax.text(47, 55, "pipe: байти йдуть підряд", ha="center", fontsize=11.5, color=MUTED)
ax.text(60, 38, "ReadLine(): \"мама мила\", \"а тато ні\", null", fontsize=11.5, fontfamily="DejaVu Sans Mono")
ax.text(60, 30, "null — кінець введення", fontsize=12, color=MUTED)
ax.text(2, 38, "Інші джерела stdin:", fontsize=12.5, fontweight="bold")
ax.text(2, 30, "dotnet run x.cs < файл — вміст файлу", fontsize=12, fontfamily="DejaVu Sans Mono")
ax.text(2, 22, "dotnet run x.cs — клавіатура, IsInputRedirected = false", fontsize=12, fontfamily="DejaVu Sans Mono")
ax.set_ylim(10, 90)
save(fig, __file__)
