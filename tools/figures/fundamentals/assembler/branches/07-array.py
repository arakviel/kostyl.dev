"""Масив long long у пам'яті та адреси елементів."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import *  # noqa: E402,F403

fig, ax = canvas(11.5, 3.6)
values = ["2", "−3", "4"]
for i, v in enumerate(values):
    x = 22 + i * 21
    box(ax, x, 40, 19, 24, v, fc=BLUE, mono=True, size=20)
    ax.text(x + 9.5, 74, f"items[{i}]", ha="center", fontsize=13, fontfamily="DejaVu Sans Mono")
    ax.text(x + 9.5, 30, f"база + {i * 8}", ha="center", fontsize=12.5)
box(ax, 85, 40, 13, 24, "?", fc="white", ls="--", mono=True, size=18)
ax.text(91.5, 74, "за масивом", ha="center", fontsize=12.5)
ax.text(91.5, 30, "база + 24", ha="center", fontsize=12.5)
ax.text(10, 52, "у регістрі\nбаза", ha="center", va="center", fontsize=13)
arrow(ax, 16, 52, 21, 52)
ax.text(50, 8, "адреса items[i] = база + i · 8;  цикл триває, поки i < 3", ha="center", fontsize=13.5)
save(fig, __file__)
