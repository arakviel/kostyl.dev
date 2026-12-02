"""Вартість винятку: Parse + catch проти TryParse (cost.cs, Release, 20 000 помилок)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
import matplotlib.pyplot as plt  # noqa: E402

from _style import INK  # noqa: E402

fig, ax = plt.subplots(figsize=(10, 4.0))
labels = ["int.Parse + catch (.NET 10)", "int.Parse + catch (.NET 11)", "int.TryParse (.NET 10)"]
values = [3.22, 1.45, 0.0079]
bars = ax.barh(labels, values, color=["#DC2626", "#F59E0B", "#16A34A"], height=0.5)
ax.set_xscale("log")
ax.set_xlabel("мікросекунд на одну помилку (логарифмічна шкала)", fontsize=12)
ax.set_xlim(0.003, 30)
for bar, v in zip(bars, values):
    ax.text(v * 1.25, bar.get_y() + bar.get_height() / 2, f"{v:g} мкс", va="center", fontsize=13, color=INK)
ax.invert_yaxis()
ax.spines[["top", "right"]].set_visible(False)
ax.tick_params(labelsize=13)
ax.set_title("20 000 помилок розбору, Release, Apple M4 Pro", fontsize=13)
from _style import save  # noqa: E402
save(fig, __file__)
