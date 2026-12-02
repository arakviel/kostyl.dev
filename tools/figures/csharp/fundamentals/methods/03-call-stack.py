"""Стек викликів у момент, коли C друкує StackTrace (callstack.cs): кожен виклик — кадр з параметрами і змінними."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from matplotlib.patches import FancyArrowPatch, Rectangle  # noqa: E402

from _style import AMBER, BLUE, GREEN, GREY, INK, RED, canvas, save  # noqa: E402

MUTED = "#475569"
fig, ax = canvas(15, 5.6)
frames = [
    ("<Main>$(args)", "args", GREY, 20),
    ("Chain.A()", "a = 1", BLUE, 38),
    ("Chain.B(int b)", "b = 2", GREEN, 56),
    ("Chain.C(int c)", "c = 3", AMBER, 74),
]
ax.text(30, 96, "стек (зростає вгору)", ha="center", fontsize=13, color=MUTED)
for name, local, fc, y in frames:
    ax.add_patch(Rectangle((8, y), 44, 16, fc=fc, ec=INK, lw=1.3))
    ax.text(10, y + 11, name, fontsize=13, fontfamily="DejaVu Sans Mono", va="center")
    ax.text(10, y + 4.5, local, fontsize=12, fontfamily="DejaVu Sans Mono", va="center", color=MUTED)
ax.text(56, 82, "вершина: виконується C", fontsize=12.5, va="center")
ax.text(56, 64, "B чекає, поки C завершиться", fontsize=12.5, va="center", color=MUTED)
ax.text(56, 46, "A чекає, поки завершиться B", fontsize=12.5, va="center", color=MUTED)
ax.text(56, 28, "точка входу: звідси все почалося", fontsize=12.5, va="center", color=MUTED)
ax.text(8, 8, "return C → кадр C зникає, виконання продовжується в B одразу після виклику C", fontsize=12.5,
        bbox=dict(fc=AMBER, ec="none", boxstyle="round,pad=0.5"))
ax.set_ylim(0, 100)
save(fig, __file__)
