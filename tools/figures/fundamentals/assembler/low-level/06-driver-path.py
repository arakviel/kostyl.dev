import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, RED, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(12, 6.6)
ax.text(1, 97, "Шлях запису від програми до пристрою", fontsize=14, fontweight="bold", va="center")
box(ax, 2, 76, 24, 14, "Програма\nWriteFile, write", fc=BLUE, size=12)
ax.plot([0, 100], [70, 70], color="#1E293B", lw=1.6, ls="--")
ax.text(99, 73, "кільце 3", ha="right", fontsize=11.5)
ax.text(99, 66.5, "кільце 0", ha="right", fontsize=11.5)
box(ax, 2, 46, 24, 16, "Ядро:\nдиспетчер\nвведення-виведення", fc=GREEN, size=12)
box(ax, 36, 40, 34, 28, "Драйвер: точка входу,\nwrite, read, ioctl,\nобробник IRQ", fc=GREEN, size=12)
box(ax, 36, 6, 34, 20, "Контролер пристрою\nрегістри: порти або MMIO", fc=AMBER, size=12)
box(ax, 78, 6, 20, 20, "Пристрій", fc=GREY, size=12.5)
arrow(ax, 14, 75.5, 14, 63.5)
ax.text(16, 73, "системний виклик", fontsize=11, va="center")
arrow(ax, 26.5, 54, 35.5, 54)
ax.text(31, 58, "запит", fontsize=11, ha="center")
arrow(ax, 53, 39.5, 53, 26.5)
ax.text(55, 33, "in / out, MMIO", fontsize=11, va="center")
arrow(ax, 70.5, 16, 77.5, 16)
arrow(ax, 88, 26.5, 69, 41, color="#DC2626", rad=-0.15)
ax.text(90, 46, "IRQ: переривання\n(лекція 8)", fontsize=11.5, color="#DC2626", ha="center", va="center")
save(fig, __file__)
