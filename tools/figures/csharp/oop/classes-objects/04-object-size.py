"""Розмір об'єкта в купі залежно від полів (memory-size.cs, Release)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
import matplotlib.pyplot as plt  # noqa: E402

from _style import INK, save  # noqa: E402

fig, ax = plt.subplots(figsize=(10, 4.2))
labels = ["class Empty {}", "один int", "два int", "три int", "int + long", "одне посилання", "Book (2 string + 2 int)"]
sizes = [24, 24, 24, 32, 32, 24, 40]
header = [16] * len(sizes)
payload = [s - 16 for s in sizes]
ax.barh(labels, header, color="#E2E8F0", edgecolor=INK, label="службова частина: 16 байт (заголовок і вказівник на тип)")
ax.barh(labels, payload, left=header, color="#86EFAC", edgecolor=INK, label="поля (мінімум 8 байт, навіть якщо полів немає)")
for i, s in enumerate(sizes):
    ax.text(s + 0.6, i, f"{s} B", va="center", fontsize=12)
ax.invert_yaxis()
ax.set_xlim(0, 48)
ax.set_xlabel("байтів у керованій купі", fontsize=12)
ax.spines[["top", "right"]].set_visible(False)
ax.tick_params(labelsize=12)
ax.legend(loc="upper center", bbox_to_anchor=(0.45, -0.2), fontsize=11, frameon=False)
save(fig, __file__)
