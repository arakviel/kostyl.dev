import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, arrow, box, canvas, plt, save  # noqa: E402

fig, ax = canvas(11, 4.2)

box(ax, 1, 34, 17, 34, "Процесор\n\nвиконує\nпрограму", fc=BLUE, size=13)

# контролер і його регістри
ax.add_patch(plt.Rectangle((36, 8), 34, 80, fc="white", ec="#1E293B", lw=1.4))
ax.text(53, 93, "Контролер пристрою", ha="center", va="center", fontsize=13.5, fontweight="bold")
box(ax, 39, 66, 28, 15, "регістр даних\nбайт туди чи звідти", fc=GREEN, size=12)
box(ax, 39, 40, 28, 15, "регістр стану\nготовий? є дані?", fc=AMBER, size=12)
box(ax, 39, 14, 28, 15, "регістр керування\nшвидкість, режим", fc=GREY, size=12)

box(ax, 82, 34, 17, 34, "Пристрій\n\nлінія зв'язку,\nклавіші, диск", fc=GREY, size=12)

for y, label, direction in ((73.5, "читає й пише", "both"), (47.5, "читає", "in"), (21.5, "пише", "out")):
    x1, x2 = (19.5, 37.5)
    if direction == "in":
        arrow(ax, x2, y, x1, y, color=ACCENT)
    elif direction == "out":
        arrow(ax, x1, y, x2, y, color=ACCENT)
    else:
        arrow(ax, x1, y, x2, y, color=ACCENT)
        arrow(ax, x2, y, x1, y, color=ACCENT)
    ax.text(28.5, y + 3, label, ha="center", va="bottom", fontsize=12)

arrow(ax, 70.5, 51, 80.5, 51)
arrow(ax, 80.5, 51, 70.5, 51)
ax.text(75.5, 54, "сигнали", ha="center", va="bottom", fontsize=12)

save(fig, __file__)
