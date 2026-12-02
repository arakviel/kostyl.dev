"""Покроково: Add у List<int> і зростання Capacity (list-capacity.cs)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from matplotlib.patches import Rectangle  # noqa: E402

from _style import AMBER, BLUE, GREEN, GREY, INK, RED, save_steps  # noqa: E402

# (елементи, ємність, старий масив, підпис)
STEPS = [
    ([], 0, None, "Новий список: Count = 0, Capacity = 0. Масиву ще немає."),
    ([1], 4, 0, "Add(1): масив порожній, виділено масив на 4 елементи. Capacity = 4."),
    ([1, 2, 3, 4], 4, None, "Add(2), Add(3), Add(4): місце є, нові масиви не потрібні. Count = 4."),
    ([1, 2, 3, 4], 4, None, "Add(5): Count дорівнює Capacity, місця немає. Потрібен більший масив."),
    ([1, 2, 3, 4, 5], 8, 4, "Виділено масив на 8, елементи 1–4 скопійовано, 5 дописано. Старий масив піде на збирання сміття."),
    ([1, 2, 3, 4, 5, 6, 7, 8], 8, None, "Add(6), Add(7), Add(8): знову без нових масивів. Count = Capacity = 8."),
]


def cells(ax, y, n_cap, items, color, title):
    ax.text(3, y + 17, title, fontsize=12, fontfamily="DejaVu Sans Mono")
    for i in range(n_cap):
        filled = i < len(items)
        ax.add_patch(Rectangle((3 + i * 11, y), 10, 13, fc=color if filled else "white", ec=INK, lw=1.3))
        if filled:
            ax.text(8 + i * 11, y + 6.5, str(items[i]), ha="center", va="center", fontsize=15, fontfamily="DejaVu Sans Mono")


def draw(ax, state):
    items, cap, old, caption = state
    ax.text(3, 95, f"Count = {len(items)}    Capacity = {cap}", fontsize=16, fontweight="bold", fontfamily="DejaVu Sans Mono")
    if cap:
        cells(ax, 55, cap, items, GREEN, "_items (поточний масив)")
    else:
        ax.text(3, 62, "_items = [] (спільний порожній масив)", fontsize=13, color="#475569")
    if old:
        cells(ax, 22, old, [1, 2, 3, 4][:old], GREY, "старий масив (більше не використовується)")
    ax.text(50, 6, caption, ha="center", va="center", fontsize=12.5,
            bbox=dict(fc=AMBER, ec="none", boxstyle="round,pad=0.5"))


steps = [(s, 4.0) for s in STEPS]
steps[-1] = (STEPS[-1], 5.5)
save_steps(__file__, steps, draw, poster=-1)
