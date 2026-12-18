"""Виміри branches.cpp (1 000 000 елементів), запуск GitHub Actions 2026-12-17."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, INK, plt, save

labels = ["перехід,\nвипадкові дані", "cmov,\nвипадкові дані", "перехід,\nвідсортовані", "cmov,\nвідсортовані"]
amd = [3.66, 0.38, 0.27, 0.38]
intel = [4.38, 0.46, 0.30, 0.47]

fig, ax = plt.subplots(figsize=(11, 4.6))
x = range(len(labels))
for shift, values, color, name in ((-0.19, amd, ACCENT, "AMD EPYC 9V45, Windows"),
                                   (0.19, intel, "#D97706", "Intel Xeon 6973P-C, Linux")):
    bars = ax.bar([i + shift for i in x], values, width=0.36, color=color, label=name)
    ax.bar_label(bars, fmt="%.2f", padding=3, fontsize=12, color=INK)
ax.set_xticks(list(x), labels, fontsize=12.5)
ax.set_ylabel("нс на елемент", fontsize=13)
ax.set_ylim(0, 5.2)
ax.spines[["top", "right"]].set_visible(False)
ax.legend(frameon=False, fontsize=12.5)
save(fig, __file__)
