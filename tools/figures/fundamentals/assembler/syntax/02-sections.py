"""Секції програми: що в них лежить і що з ними можна робити під час виконання."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, box, canvas, plt, save

fig, ax = canvas(11, 4.6)
for x, title in ((12, "секція (MASM / NASM)"), (44, "що в ній лежить"), (69, "дозволено"), (88, "у файлі")):
    ax.text(x, 95, title, ha="center", va="center", fontsize=12, fontweight="bold")
rows = [
    (".code\nsection .text", "інструкції функцій", "читати,\nвиконувати", "байти\nкоду", BLUE),
    (".const\nsection .rodata", "сталі значення", "лише\nчитати", "значення", GREY),
    (".data\nsection .data", "змінні з початковим\nзначенням", "читати,\nзаписувати", "значення", GREEN),
    (".data?\nsection .bss", "зарезервоване місце\nбез значень", "читати,\nзаписувати", "лише\nрозмір", AMBER),
]
for i, (name, what, rights, stored, color) in enumerate(rows):
    y = 68 - i * 21
    box(ax, 1, y, 22, 17, name, fc=color, mono=True, size=12)
    box(ax, 27, y, 34, 17, what, fc="white", size=12)
    box(ax, 63, y, 13, 17, rights, fc="white", size=12)
    box(ax, 80, y, 16, 17, stored, fc="white", size=12)
save(fig, __file__)
plt.close(fig)
