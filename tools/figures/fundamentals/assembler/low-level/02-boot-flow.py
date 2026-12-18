import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, RED, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(12, 5.6)
ax.text(1, 96, "Старт комп'ютера", fontsize=14, fontweight="bold", va="center")
box(ax, 1, 66, 15, 18, "Живлення\nта скидання", fc=GREY, size=12)
box(ax, 22, 66, 17, 18, "Прошивка:\nперевірка\nапаратури", fc=AMBER, size=12)
arrow(ax, 17, 75, 21.5, 75)

ax.text(44, 92, "BIOS (Legacy)", fontsize=12.5, fontweight="bold", va="center")
box(ax, 44, 66, 17, 18, "Перший сектор\nдиска (MBR)\nза 0x7C00", fc=BLUE, size=11.5)
box(ax, 66, 66, 15, 18, "Другий етап\nзавантажувача", fc=BLUE, size=11.5)
arrow(ax, 39.5, 75, 43.5, 75)
arrow(ax, 61.5, 75, 65.5, 75)

ax.text(44, 54, "UEFI", fontsize=12.5, fontweight="bold", va="center")
box(ax, 44, 28, 17, 18, "Розділ ESP\n(FAT): файл\n.EFI", fc=GREEN, size=11.5)
box(ax, 66, 28, 15, 18, "Завантажувач\nна C або\nасемблері", fc=GREEN, size=11.5)
ax.plot([31, 31, 31], [65, 37.5, 37.5], color='#1E293B', lw=1.6)
arrow(ax, 31, 37.5, 43.5, 37.5)
arrow(ax, 61.5, 37.5, 65.5, 37.5)

box(ax, 87, 40, 12, 32, "Ядро ОС", fc=RED, size=13)
arrow(ax, 81.5, 75, 86.5, 62, rad=0.0)
arrow(ax, 81.5, 37.5, 86.5, 48)

ax.text(1, 14, "BIOS: код виконується в реальному режимі, 16 біт.   UEFI: прошивка вже в 64-бітному режимі, програма отримує сервіси через таблицю.",
        fontsize=11, va="center")
ax.text(1, 6, "Завантажувач завантажує ядро в пам'ять і передає йому керування.", fontsize=11, va="center")
save(fig, __file__)
