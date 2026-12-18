import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, RED, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(11, 5.2)

ax.text(2, 95, "Кільце 3 — режим користувача (CS = 0x33, два молодші біти = 3)", fontsize=13, fontweight="bold")
box(ax, 2, 70, 38, 18, "ваша програма\nin al, dx", fc=BLUE, mono=True, size=13)
box(ax, 60, 70, 38, 18, "ваша програма\nзапит до ОС\nWriteFile, write", fc=GREEN, size=13)

ax.plot([0, 100], [58, 58], color="#1E293B", lw=1.6, ls="--")
ax.text(50, 54.5, "межа привілеїв", ha="center", va="center", fontsize=12)

ax.text(2, 50, "Кільце 0 — режим ядра", fontsize=13, fontweight="bold")
box(ax, 2, 24, 38, 18, "обробник винятку\nзагального захисту (#GP)", fc=RED, size=12.5)
box(ax, 60, 24, 38, 18, "ядро та драйвер\nin / out", fc=GREEN, size=13)
box(ax, 60, 1, 38, 13, "контролер пристрою", fc=AMBER, size=13)

arrow(ax, 21, 69, 21, 43.5, color="#DC2626")
ax.text(23, 64, "заборонено процесором", ha="left", va="center", fontsize=12)
arrow(ax, 21, 23, 21, 12, color="#DC2626")
box(ax, 2, 1, 38, 10, "програму завершено", fc=GREY, size=12.5)
arrow(ax, 79, 69, 79, 43.5, color=ACCENT)
ax.text(77, 64, "системний виклик", ha="right", va="center", fontsize=12)
arrow(ax, 79, 23, 79, 15, color=ACCENT)

save(fig, __file__)
