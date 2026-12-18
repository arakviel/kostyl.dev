"""Виміри matrix.cpp, запуск GitHub Actions 2026-12-17."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, INK, plt, save

sizes = ["n = 128\n64 КБ", "n = 1024\n4 МБ", "n = 4096\n64 МБ"]
data = {"AMD EPYC 9V45, Windows": ([0.28, 0.30, 0.29], [0.49, 3.23, 6.66]),
        "Intel Xeon 6973P-C, Linux": ([0.33, 0.31, 0.60], [0.60, 6.09, 6.84])}

fig, axes = plt.subplots(1, 2, figsize=(12, 4.4), sharey=True)
for ax, (cpu, (rows, columns)) in zip(axes, data.items()):
    for shift, values, color, name in ((-0.19, rows, ACCENT, "по рядках"), (0.19, columns, "#D97706", "по стовпцях")):
        bars = ax.bar([i + shift for i in range(3)], values, width=0.36, color=color, label=name)
        ax.bar_label(bars, fmt="%.2f", padding=3, fontsize=11.5, color=INK)
    ax.set_title(cpu, fontsize=13)
    ax.set_xticks(range(3), sizes, fontsize=12)
    ax.set_ylim(0, 8)
    ax.spines[["top", "right"]].set_visible(False)
axes[0].set_ylabel("нс на елемент", fontsize=13)
axes[0].legend(frameon=False, fontsize=12.5, loc="upper left")
fig.tight_layout()
save(fig, __file__)
