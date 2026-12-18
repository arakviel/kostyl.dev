import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, RED, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(11.5, 6.4)

levels = [
    (78, "Застосунок і бібліотеки", "C#, C++, runtime; асемблер: кодеки та криптобібліотеки", BLUE),
    (60, "Ядро операційної системи", "планувальник, пам'ять; асемблер: вхід у ядро, перемикання контексту", GREEN),
    (42, "Драйвери пристроїв", "працюють у режимі ядра; пишуть у регістри контролерів; асемблер рідко", GREEN),
    (24, "Прошивка (BIOS, UEFI) і завантажувач", "перші інструкції після скидання, потім запуск ядра; багато асемблера", AMBER),
    (6, "Апаратура", "процесор, пам'ять, контролери з портами та регістрами", GREY),
]
for y, title, text, color in levels:
    box(ax, 22, y, 76, 14, "", fc=color)
    ax.text(24.5, y + 9.2, title, fontsize=13.5, fontweight="bold", va="center")
    ax.text(24.5, y + 4, text, fontsize=11, va="center")

ax.text(1, 91, "Режим користувача\n(кільце 3)", fontsize=12, fontweight="bold", va="top")
ax.plot([0, 100], [57.5, 57.5], color="#1E293B", lw=1.6, ls="--")
ax.text(1, 52, "Режим ядра\n(кільце 0)", fontsize=12, fontweight="bold", va="top")
ax.text(1, 21, "Без ОС", fontsize=12, fontweight="bold", va="top")
ax.plot([0, 100], [22.5, 22.5], color="#1E293B", lw=1.0, ls=":")

for y in (78, 60, 42, 24):
    arrow(ax, 60, y, 60, y - 4, lw=1.4)
ax.text(100, 97.5, "запит униз, відповідь і переривання вгору", fontsize=11.5, ha="right", va="center")
save(fig, __file__)
