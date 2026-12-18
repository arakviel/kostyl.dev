import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, arrow, box, canvas, save

fig, ax = canvas(13, 5.2)


def column(x, title, cells, rsp_row, note):
    ax.text(x + 10, 96, title, ha="center", fontsize=13.5, fontweight="bold", fontfamily="DejaVu Sans Mono")
    for i, (value, color, ls) in enumerate(cells):
        y = 70 - i * 15
        box(ax, x, y, 20, 11, value, fc=color, mono=True, size=13, ls=ls)
    y = 70 - rsp_row * 15 + 5.5
    arrow(ax, x + 25.5, y, x + 21.5, y, color="#2563EB", lw=2)
    ax.text(x + 26, y, "RSP", va="center", fontsize=13, color="#2563EB", fontweight="bold")
    ax.text(x + 10, 4, note, ha="center", va="center", fontsize=12)


for i, a in enumerate(["ADR+8", "ADR", "ADR−8", "ADR−16"]):
    ax.text(3.5, 75.5 - i * 15, a, ha="right", va="center", fontsize=12.5, fontfamily="DejaVu Sans Mono")

column(5, "на старті", [("...", GREY, "-"), ("повернення", AMBER, "-"), ("", "#FFFFFF", "--"), ("", "#FFFFFF", "--")],
       1, "RSP = ADR")
column(38, "push rcx", [("...", GREY, "-"), ("повернення", AMBER, "-"), ("7", GREEN, "-"), ("", "#FFFFFF", "--")],
       2, "RSP = ADR − 8\n[RSP] = 7")
column(71, "pop rax", [("...", GREY, "-"), ("повернення", AMBER, "-"), ("7 (стара)", "#FFFFFF", "--"), ("", "#FFFFFF", "--")],
       1, "RAX = 7, RSP = ADR\nбайти 7 не стерті")
save(fig, __file__)
