"""Кортеж (string Name, int Age) — структура ValueTuple з полями Item1 і Item2; імена Name і Age існують лише для компілятора."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from matplotlib.patches import FancyArrowPatch, Rectangle  # noqa: E402

from _style import AMBER, BLUE, GREEN, GREY, INK, canvas, save  # noqa: E402

MUTED = "#475569"
fig, ax = canvas(15, 5.2)
ax.text(2, 94, "у коді", fontsize=13, fontweight="bold")
ax.text(2, 84, "(string Name, int Age) person = (\"Олена\", 19);", fontsize=14, fontfamily="DejaVu Sans Mono")
ax.text(2, 74, "person.Name   person.Age   person.Item1   person.Item2", fontsize=13, fontfamily="DejaVu Sans Mono",
        color=MUTED)

ax.text(2, 60, "у пам'яті: структура System.ValueTuple<string, int>", fontsize=13, fontweight="bold")
ax.add_patch(Rectangle((8, 30), 70, 22, fc="white", ec=INK, lw=1.4))
ax.add_patch(Rectangle((8, 40), 35, 12, fc=GREEN, ec=INK, lw=1.3))
ax.add_patch(Rectangle((43, 40), 35, 12, fc=BLUE, ec=INK, lw=1.3))
ax.text(25.5, 46, "Item1: посилання", ha="center", va="center", fontsize=12, fontfamily="DejaVu Sans Mono")
ax.text(60.5, 46, "Item2: 19", ha="center", va="center", fontsize=12, fontfamily="DejaVu Sans Mono")
ax.text(25.5, 35, "← Name", ha="center", va="center", fontsize=12, color="#B45309", fontfamily="DejaVu Sans Mono")
ax.text(60.5, 35, "← Age", ha="center", va="center", fontsize=12, color="#B45309", fontfamily="DejaVu Sans Mono")
ax.text(82, 46, "значення, а не об'єкт у купі:\nлежить там, де змінна person", va="center", fontsize=11.5, linespacing=1.4)
ax.add_patch(Rectangle((8, 8), 24, 10, fc=AMBER, ec=INK, lw=1.2))
ax.text(20, 13, "\"Олена\" (купа)", ha="center", va="center", fontsize=11, fontfamily="DejaVu Sans Mono")
ax.add_patch(FancyArrowPatch((15, 40), (15, 18.5), arrowstyle="-|>", mutation_scale=14, lw=1.3, color=INK))
ax.text(36, 13, "Name і Age — імена для компілятора;\nу самому значенні поля завжди Item1 і Item2", va="center",
        fontsize=11.5, linespacing=1.4, color=MUTED)
ax.set_ylim(2, 100)
save(fig, __file__)
