"""Карта курсу: п'ятнадцять лекцій за блоками."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(13, 6.6)


def group(x, y, w, title, color, items):
    ax.text(x + w / 2, y + 16.5, title, ha="center", fontsize=12.5, weight="bold")
    for i, (num, name) in enumerate(items):
        box(ax, x, y - i * 9.2, w, 8, f"{num}  {name}", fc=color, size=11)


group(1, 80, 31, "Основи", BLUE, [("1", "вступ, build"), ("2", "архітектура x86-64"), ("3", "синтаксис"), ("4", "регістри й арифметика")])
group(35, 80, 31, "Пам'ять і керування", GREEN, [("5", "пам'ять, стек, виклики"), ("6", "біти, прапорці, цикли"), ("7", "переходи, рядки")])
group(69, 80, 30, "Система й обладнання", AMBER, [("8", "переривання"), ("9", "порти, AVR-ввід/вивід"), ("11", "мікроконтролер AVR")])
group(1, 30, 31, "Швидкодія й інструменти", GREY, [("10", "оптимізація"), ("12", "інструменти, дебагери")])
group(35, 30, 31, "Поєднання з C/C++", GREY, [("13", "угоди про виклики, ABI")])
group(69, 30, 30, "Підсумок", RED, [("14", "низький рівень"), ("15", "проєкт")])
save(fig, __file__)
