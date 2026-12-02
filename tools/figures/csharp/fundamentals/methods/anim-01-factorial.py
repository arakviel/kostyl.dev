"""Покроково: стек викликів Factorial(4) росте до базового випадку, потім кадри повертають результати."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from matplotlib.patches import Rectangle  # noqa: E402

from _style import AMBER, BLUE, GREEN, GREY, INK, RED, save_steps  # noqa: E402

MUTED = "#475569"
# стан: (кадри знизу вгору як (n, текст, колір), підпис, результат)
STEPS = [
    ([(4, "чекає: 4 * Factorial(3)", BLUE)], "Factorial(4): n = 4, базовий випадок не підходить, викликається Factorial(3).", None),
    ([(4, "чекає: 4 * Factorial(3)", GREY), (3, "чекає: 3 * Factorial(2)", BLUE)],
     "Новий кадр з власним n = 3. Кадр n = 4 чекає на результат.", None),
    ([(4, "чекає: 4 * Factorial(3)", GREY), (3, "чекає: 3 * Factorial(2)", GREY), (2, "чекає: 2 * Factorial(1)", BLUE)],
     "Ще один кадр: n = 2. Стек росте з кожним викликом.", None),
    ([(4, "чекає: 4 * Factorial(3)", GREY), (3, "чекає: 3 * Factorial(2)", GREY), (2, "чекає: 2 * Factorial(1)", GREY),
      (1, "n <= 1: повертає 1", AMBER)], "Базовий випадок: n = 1. Метод повертає 1 без нового виклику — стек більше не росте.", None),
    ([(4, "чекає: 4 * Factorial(3)", GREY), (3, "чекає: 3 * Factorial(2)", GREY), (2, "2 * 1 = 2: повертає 2", GREEN)],
     "Кадр n = 1 зник. Кадр n = 2 отримав 1 і повертає 2 * 1 = 2.", None),
    ([(4, "чекає: 4 * Factorial(3)", GREY), (3, "3 * 2 = 6: повертає 6", GREEN)],
     "Кадр n = 3 отримав 2 і повертає 3 * 2 = 6.", None),
    ([(4, "4 * 6 = 24: повертає 24", GREEN)], "Кадр n = 4 отримав 6 і повертає 4 * 6 = 24.", None),
    ([], "Стек порожній: Factorial(4) = 24. Кожен виклик мав власний n, тому значення не змішувалися.", 24),
]


def draw(ax, state):
    frames, caption, result = state
    ax.text(50, 94, "Стек викликів Factorial(4)", ha="center", fontsize=18, fontweight="bold")
    ax.text(10, 27, "дно стека: перший виклик", fontsize=13, color=MUTED)
    for i, (n, text, fc) in enumerate(frames):
        y = 36 + i * 14
        ax.add_patch(Rectangle((10, y - 5), 52, 12.5, fc=fc, ec=INK, lw=1.4))
        ax.text(12, y + 3.5, f"Factorial(n = {n})", fontsize=15, fontfamily="DejaVu Sans Mono", va="center")
        ax.text(12, y - 1.5, text, fontsize=12.5, fontfamily="DejaVu Sans Mono", va="center", color=MUTED)
    if result is not None:
        ax.add_patch(Rectangle((66, 52), 26, 16, fc=GREEN, ec=INK, lw=1.4))
        ax.text(79, 60, "результат: 24", ha="center", va="center", fontsize=15, fontfamily="DejaVu Sans Mono")
    ax.text(50, 10, caption, ha="center", va="center", fontsize=14.5, linespacing=1.4,
            bbox=dict(fc=AMBER, ec="none", boxstyle="round,pad=0.6"))


steps = [(s, 3.6) for s in STEPS]
steps[-1] = (STEPS[-1], 5.5)
save_steps(__file__, steps, draw, poster=3)
