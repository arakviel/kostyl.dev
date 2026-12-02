"""Покроково: розмотування стека для samples/csharp/fundamentals/17-exceptions/unwind.cs."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from matplotlib.patches import FancyArrowPatch, Rectangle  # noqa: E402

from _style import AMBER, BLUE, GREEN, GREY, INK, RED, save_steps  # noqa: E402

MUTED = "#475569"
LOG = [
    "Main: виклик A",
    "  A: виклик B",
    "    B: виклик C",
    "      C: throw",
    "    B: finally",
    "  A: finally",
    "Main: catch — зламалось у C",
]
# (кадри стека знизу вгору, яка рамка активна, скільки рядків журналу, колір активної, підпис)
STEPS = [
    (["Main", "A", "B", "C"], 3, 3, GREEN, "Виклики Main -> A -> B -> C. Метод C ще не кинув виняток."),
    (["Main", "A", "B", "C"], 3, 4, RED, "C виконує throw: створюється InvalidOperationException, звичайний порядок виконання зупинено."),
    (["Main", "A", "B"], 2, 5, AMBER, "У C немає catch, кадр C прибрано. У B є лише catch FormatException: не підходить. Виконується finally."),
    (["Main", "A"], 1, 6, AMBER, "Кадр B прибрано. У A немає catch, але є finally: він виконується, кадр A прибрано."),
    (["Main"], 0, 7, GREEN, "У Main є catch (InvalidOperationException): він підходить, виняток оброблено, програма продовжується."),
]


def draw(ax, state):
    frames, active, nlog, color, caption = state
    ax.text(2, 95, "Стек викликів", fontsize=15, fontweight="bold")
    base_y = 14
    for i, name in enumerate(frames):
        y = base_y + i * 17
        is_top = i == active
        ax.add_patch(Rectangle((4, y), 34, 14, fc=color if is_top else GREY, ec=INK, lw=2.4 if is_top else 1.3))
        ax.text(21, y + 7, name, ha="center", va="center", fontsize=17, fontfamily="DejaVu Sans Mono")
    ax.add_patch(FancyArrowPatch((41, 20), (41, 80), arrowstyle="-|>", mutation_scale=16, lw=1.6, color=MUTED))
    ax.text(43, 50, "виклики\nглибше", fontsize=11, color=MUTED, va="center")
    ax.text(58, 95, "Вивід програми", fontsize=15, fontweight="bold")
    ax.add_patch(Rectangle((58, 22), 40, 66, fc="#0F172A", ec=INK, lw=1.2))
    for i in range(nlog):
        ax.text(60, 83 - i * 8.5, LOG[i], fontsize=12.5, fontfamily="DejaVu Sans Mono", color="#E2E8F0", va="center")
    ax.text(50, 5, caption, ha="center", va="center", fontsize=12.5,
            bbox=dict(fc=AMBER, ec="none", boxstyle="round,pad=0.5"))


steps = [(s, 4.5) for s in STEPS]
steps[-1] = (STEPS[-1], 6.0)
save_steps(__file__, steps, draw, poster=-1)
