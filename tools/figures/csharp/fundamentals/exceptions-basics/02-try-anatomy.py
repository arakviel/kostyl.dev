"""Будова try/catch/finally."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, RED, anatomy, save  # noqa: E402

LINES = [
    "try",
    "{",
    "    int n = int.Parse(text);",
    "}",
    "catch (FormatException ex)",
    "{",
    "    Console.WriteLine(ex.Message);",
    "}",
    "finally",
    "{",
    "    Console.WriteLine(\"завжди\");",
    "}",
]
MARKS = [(0, 0, 3, BLUE), (2, 4, 24, GREEN), (4, 0, 5, AMBER), (4, 7, 15, RED), (4, 23, 2, GREY), (6, 4, 26, GREY),
         (8, 0, 7, BLUE), (10, 4, 28, GREEN)]
NOTES = [
    (0, 3, "try: захищений блок", 60, 94, "left"),
    (2, 28, "код, який може кинути виняток", 60, 79.6, "left"),
    (4, 27, "catch: ловить лише FormatException;\nex — об'єкт пійманого винятку", 60, 65.2, "left"),
    (6, 33, "ex.Message — текст причини", 60, 50.8, "left"),
    (8, 7, "finally: блок після try або catch", 60, 36.4, "left"),
    (10, 33, "виконується і при return, і при винятку", 60, 22, "left"),
]
fig, ax = anatomy(13, 5.8, LINES, MARKS, NOTES, y0=94, step=7.2, x0=2, size=15, scale=0.96)
ax.set_ylim(0, 100)
save(fig, __file__)
