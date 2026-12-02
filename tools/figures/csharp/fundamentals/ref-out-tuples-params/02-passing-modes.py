"""Що передається в метод: значення, ref, out (ref-forms.cs, out-forms.cs)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from matplotlib.patches import FancyArrowPatch, Rectangle  # noqa: E402

from _style import AMBER, BLUE, GREEN, GREY, INK, RED, canvas, save  # noqa: E402

MUTED = "#475569"
fig, ax = canvas(15, 5.2)


def cell(x, y, w, text, fc="white", ec=INK, size=13):
    ax.add_patch(Rectangle((x, y), w, 11, fc=fc, ec=ec, lw=1.3))
    ax.text(x + w / 2, y + 5.5, text, ha="center", va="center", fontsize=size, fontfamily="DejaVu Sans Mono")


def panel(x0, title, sub, callee_text, callee_fc, link=None, note=""):
    ax.text(x0 + 15, 94, title, ha="center", fontsize=14, fontweight="bold", fontfamily="DejaVu Sans Mono")
    ax.text(x0 + 15, 86, sub, ha="center", fontsize=11.5, color=MUTED)
    ax.text(x0, 70, "викликач", fontsize=11, color=MUTED)
    ax.text(x0 + 2, 59, "a", fontsize=13, fontfamily="DejaVu Sans Mono", va="center")
    cell(x0 + 8, 54, 12, "1")
    ax.text(x0, 36, "метод", fontsize=11, color=MUTED)
    ax.text(x0 + 2, 25, "x", fontsize=13, fontfamily="DejaVu Sans Mono", va="center")
    cell(x0 + 8, 20, 12, callee_text, callee_fc)
    if link:
        ax.add_patch(FancyArrowPatch((x0 + 14, 31.5), (x0 + 14, 53.5), arrowstyle="-|>", mutation_scale=14, lw=1.6,
                                     color=link, ls="-"))
    ax.text(x0 + 15, 8, note, ha="center", fontsize=11.5, linespacing=1.35)


panel(2, "int x", "за значенням", "1", GREY, None, "копія числа: зміна x\nне чіпає a")
panel(36, "ref int x", "псевдонім змінної", "→ a", "white", "#16A34A", "x — інша назва для a:\nзміна x змінює a")
panel(70, "out int x", "результат у змінну", "?", AMBER, "#D97706", "метод зобов'язаний записати x;\nзначення a до виклику не читається")
ax.plot([34, 34], [6, 92], color="#CBD5E1", lw=1.2)
ax.plot([68, 68], [6, 92], color="#CBD5E1", lw=1.2)
ax.set_ylim(0, 100)
save(fig, __file__)
