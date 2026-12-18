import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(12, 7.2)
ax.text(1, 99, "Два стеки: збережений контекст призупиненої співпрограми", fontsize=14, fontweight="bold", va="center")


def stack(x, title, ctx, rows):
    ax.text(x + 17, 92, title, fontsize=12.5, ha="center", fontweight="bold")
    box(ax, x + 4, 76, 26, 9, ctx, fc=AMBER, size=11.5, mono=True)
    arrow(ax, x + 17, 75.2, x + 17, 70.8)
    y = 62
    for i, (text, color) in enumerate(rows):
        box(ax, x, y, 34, 6.5, text, fc=color, size=10.5, mono=True)
        ax.text(x - 1.5, y + 3.2, f"+{8 * i}", ha="right", va="center", fontsize=10.5, fontfamily="DejaVu Sans Mono")
        y -= 8


stack(6, "Стек A (головна програма)", "ctx_a.sp", [("r15", BLUE), ("r14", BLUE), ("r13", BLUE), ("r12", BLUE), ("rbx = 0x1111", AMBER), ("rbp", BLUE),
                                                  ("адреса повернення в calc", GREY)])
stack(55, "Стек B (співпрограма)", "ctx_b.sp", [("r15 = 0", BLUE), ("r14 = 0", BLUE), ("r13 = 0", BLUE), ("r12 = 0", BLUE), ("rbx = 0", BLUE),
                                              ("rbp = 0", BLUE), ("адреса входу b_entry", GREEN), ("«адреса повернення» = 0", GREY)])
ax.text(1, 0, "Зміщення від збереженого RSP. Верх стека — перший рядок: pop знімає рядки зверху вниз.", fontsize=11, va="center")
save(fig, __file__)
