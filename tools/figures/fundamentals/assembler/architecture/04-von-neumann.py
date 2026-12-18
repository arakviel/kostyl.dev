"""Модель фон Неймана: процесор, пам'ять з кодом і даними, пристрої введення-виведення."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, arrow, box, canvas, plt, save

fig, ax = canvas(10, 4.8)
box(ax, 1, 18, 32, 76, "", fc="white")
ax.text(17, 88, "Процесор", ha="center", va="center", fontsize=15, fontweight="bold")
box(ax, 3, 62, 28, 18, "пристрій керування\n(RIP, декодер)", fc=BLUE, size=12)
box(ax, 3, 42, 28, 14, "АЛП: обчислення", fc=AMBER, size=12)
box(ax, 3, 22, 28, 14, "регістри, RFLAGS", fc=GREEN, size=12)

box(ax, 67, 18, 32, 76, "", fc="white")
ax.text(83, 88, "Пам'ять", ha="center", va="center", fontsize=15, fontweight="bold")
box(ax, 69, 54, 28, 24, "інструкції\n48 8B C1\n48 03 C2 …", fc=GREY, size=12, mono=True)
box(ax, 69, 24, 28, 24, "дані\nFB EA 07\nA0 86 01 00 …", fc=GREY, size=12, mono=True)

arrow(ax, 67, 70, 33.6, 70, "інструкція", size=12)
arrow(ax, 33.6, 36, 66.4, 36, size=12)
arrow(ax, 66.4, 31, 33.6, 31, size=12)
ax.text(50, 40, "читання і запис даних", ha="center", va="bottom", fontsize=11)

box(ax, 18, 1, 64, 9, "введення та виведення: клавіатура, екран, диск", fc=GREY, size=11)
arrow(ax, 28, 17, 36, 11)
arrow(ax, 64, 11, 72, 17)
save(fig, __file__)
plt.close(fig)
