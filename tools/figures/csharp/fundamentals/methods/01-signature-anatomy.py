"""Анатомія методу (Calc.Clamp з methods-forms.cs)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, RED, anatomy, save  # noqa: E402

LINES = [
    "public static int Clamp(int value, int min, int max)",
    "{",
    "    if (value < min)",
    "        return min;",
    "    return value > max ? max : value;",
    "}",
]
MARKS = [(0, 0, 6, AMBER), (0, 7, 6, AMBER), (0, 14, 3, BLUE), (0, 18, 5, GREEN), (0, 24, 9, GREY),
         (0, 35, 7, GREY), (0, 44, 7, GREY), (3, 8, 10, RED), (4, 4, 33, RED)]
NOTES = [
    (0, 3, "модифікатор доступу:\npublic — видно ззовні класу", 12, 97, "center"),
    (0, 10, "static — метод належить\nтипу, а не об'єкту", 38, 97, "center"),
    (0, 15.5, "тип результату:\nint або void", 60, 97, "center"),
    (0, 20.5, "ім'я: PascalCase,\nдієслово або запитання", 82, 97, "center"),
    (0, 33, "параметр: тип і ім'я,\nкілька — через кому", 76, 64, "left"),
    (2, 17.5, "тіло — блок з інструкцій", 62, 56, "left"),
    (3, 19.5, "return завершує метод і повертає значення", 62, 46, "left"),
]
fig, ax = anatomy(16, 5.4, LINES, MARKS, NOTES, y0=76, step=10, x0=10, size=15)
ax.text(10, 5, "сигнатура = ім'я + типи параметрів: Clamp(int, int, int); тип результату в сигнатуру не входить",
        fontsize=12.5, color="#475569")
ax.set_ylim(0, 100)
save(fig, __file__)
