"""Кадр rb_pack після пролога: Windows і Linux."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(12.5, 6.6)


def column(x, title, rows, note=None):
    ax.text(x + 18, 98, title, ha="center", fontsize=14, weight="bold")
    y = 90
    for addr, text, color, h in rows:
        y -= h
        box(ax, x, y, 36, h - 1.0, text, fc=color, size=11.5)
        ax.text(x - 1.5, y + (h - 1.0) / 2, addr, ha="right", va="center", fontsize=11.5, fontfamily="DejaVu Sans Mono")
    return y


win = [("+0", "тіньовий простір для rb_encode\nі rb_adler32 (32 байти)", GREY, 15),
       ("+32", "збережений r13", AMBER, 8), ("+40", "збережений r12", AMBER, 8), ("+48", "збережений rbx", AMBER, 8),
       ("+56", "адреса повернення в main", RED, 8),
       ("+64", "тіньовий простір main\n(32 байти)", GREY, 15), ("+96", "info: п'ятий параметр", GREEN, 8)]
lin = [("+0", "збережений r13", AMBER, 8), ("+8", "збережений r12", AMBER, 8), ("+16", "збережений rbx", AMBER, 8),
       ("+24", "адреса повернення в main", RED, 8)]
column(10, "Windows x64", win)
column(60, "System V", lin)
ax.text(78, 48, "info прийшов у R8,\nтому стек не читається:\nmov r13, r8", ha="center", va="top", fontsize=12, linespacing=1.4)
ax.text(28, 3, "зсуви від RSP після push rbx, push r12, push r13 і sub rsp, 32", ha="center", fontsize=11)
ax.text(78, 3, "зсуви від RSP після трьох push", ha="center", fontsize=11)
save(fig, __file__)
