"""Пошук у List, HashSet і Dictionary (lookup-cost.cs, Release, 100 000 елементів, 2 000 запитів)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
import matplotlib.pyplot as plt  # noqa: E402

from _style import INK, save  # noqa: E402

fig, ax = plt.subplots(figsize=(10, 3.8))
labels = ["List.Contains", "Dictionary.ContainsKey", "HashSet.Contains"]
values = [11.6, 0.002, 0.003]
bars = ax.barh(labels, values, color=["#DC2626", "#F59E0B", "#16A34A"], height=0.5)
ax.set_xscale("log")
ax.set_xlim(0.001, 200)
ax.set_xlabel("мілісекунд на 2 000 запитів (логарифмічна шкала)", fontsize=12)
for bar, v in zip(bars, values):
    ax.text(v * 1.3, bar.get_y() + bar.get_height() / 2, f"{v:g} мс", va="center", fontsize=13, color=INK)
ax.invert_yaxis()
ax.spines[["top", "right"]].set_visible(False)
ax.tick_params(labelsize=13)
ax.set_title("Пошук відсутнього елемента серед 100 000, Release, Apple M4 Pro", fontsize=13)
save(fig, __file__)
