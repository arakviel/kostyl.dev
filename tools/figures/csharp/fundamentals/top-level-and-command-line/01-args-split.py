"""Як командний рядок стає масивом args (greet.cs): shell ділить рядок на слова, лапки об'єднують слова."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from matplotlib.patches import FancyArrowPatch, Rectangle  # noqa: E402

from _style import AMBER, BLUE, GREEN, GREY, INK, RED, box, canvas, save  # noqa: E402

MUTED = "#475569"
fig, ax = canvas(15, 5.4)
words = [("dotnet", GREY, 8), ("run", GREY, 6), ("greet.cs", GREY, 11), ("--", AMBER, 4), ("--name", GREEN, 9),
         ("\"Олена Коваль\"", GREEN, 20), ("-v", GREEN, 5)]
x = 3
pos = []
for text, fc, w in words:
    box(ax, x, 74, w, 10, text, fc=fc, mono=True, size=13)
    pos.append((x, w))
    x += w + 2
def bracket(x1, x2, text, color):
    ax.plot([x1, x1, x2, x2], [86, 88, 88, 86], color=color, lw=1.3)
    ax.text((x1 + x2) / 2, 92, text, ha="center", fontsize=12, color=color)


bracket(3, 32, "команда dotnet run", MUTED)
bracket(34, 38, "роздільник", "#B45309")
bracket(40, 78, "аргументи програми, які отримує args", "#15803D")
ax.text(18, 8, "shell ділить рядок на слова за пробілами; слова в лапках лишаються одним словом", fontsize=12, color=MUTED)

# масив args
ax.text(3, 40, "args", fontsize=15, fontfamily="DejaVu Sans Mono", va="center")
cells = [("--name", pos[4]), ("Олена Коваль", pos[5]), ("-v", pos[6])]
for i, (text, (px, pw)) in enumerate(cells):
    cx = 18 + i * 25
    ax.add_patch(Rectangle((cx, 34), 24, 12, fc=GREEN, ec=INK, lw=1.2))
    ax.text(cx + 12, 40, text, ha="center", va="center", fontsize=13, fontfamily="DejaVu Sans Mono")
    ax.text(cx + 12, 30, f"args[{i}]", ha="center", va="center", fontsize=11.5, color=MUTED,
            fontfamily="DejaVu Sans Mono")
    ax.add_patch(FancyArrowPatch((px + pw / 2, 73), (cx + 12, 47.5), arrowstyle="-|>", mutation_scale=14, lw=1.2,
                                 color=MUTED))
ax.text(18, 20, "args.Length = 3. Лапки до програми не доходять: у args[1] — Олена Коваль без лапок.", fontsize=13,
        va="center", bbox=dict(fc=AMBER, ec="none", boxstyle="round,pad=0.5"))
ax.set_ylim(2, 100)
save(fig, __file__)
