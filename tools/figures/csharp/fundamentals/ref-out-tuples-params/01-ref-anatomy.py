"""Анатомія ref: слово ref в оголошенні параметрів і в місці виклику (ref-forms.cs)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, RED, anatomy, save  # noqa: E402

LINES = [
    "static void Swap(ref int x, ref int y)",
    "int a = 1, b = 2;",
    "Swap(ref a, ref b);",
]
MARKS = [(0, 12, 4, GREEN), (0, 22, 3, AMBER), (0, 22 + 12, 0, GREY),
         (0, 29, 3, GREEN), (0, 33, 5, AMBER), (2, 5, 3, GREEN), (2, 9, 1, AMBER), (2, 12, 3, GREEN), (2, 16, 1, AMBER)]
MARKS = [(0, 17, 3, GREEN), (0, 21, 5, AMBER), (0, 28, 3, GREEN), (0, 32, 5, AMBER),
         (2, 5, 3, GREEN), (2, 9, 1, AMBER), (2, 12, 3, GREEN), (2, 16, 1, AMBER)]
NOTES = [
    (0, 18.5, "ref в оголошенні: параметр —\nпсевдонім змінної викликача", 22, 97, "center"),
    (0, 33, "x і y — не копії,\nа інші імена для a і b", 70, 97, "center"),
    (2, 6.5, "ref у виклику теж обов'язковий:\nвидно, що метод може змінити змінну", 20, 26, "left"),
    (2, 13, "a і b мають бути присвоєні\nдо виклику (інакше CS0165)", 66, 26, "left"),
]
fig, ax = anatomy(15, 4.4, LINES, MARKS, NOTES, y0=72, step=12, x0=8, size=16)
ax.set_ylim(10, 100)
save(fig, __file__)
