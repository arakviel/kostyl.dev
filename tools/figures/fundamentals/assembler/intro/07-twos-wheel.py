import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import *  # noqa: E402,F403

import math

fig, ax = plt.subplots(figsize=(8, 7.4))
ax.set_xlim(-1.75, 1.75)
ax.set_ylim(-1.65, 1.6)
ax.set_aspect("equal")
ax.axis("off")
for v in range(16):
    angle = math.radians(90 - v * 22.5)
    x, y = math.cos(angle), math.sin(angle)
    negative = v >= 8
    ax.add_patch(plt.Circle((x, y), 0.17, fc=RED if negative else GREEN, ec=INK, lw=1.3))
    ax.text(x, y, f"{v:04b}", ha="center", va="center", fontsize=11, fontfamily="DejaVu Sans Mono")
    ax.text(x * 1.34, y * 1.34, str(v - 16 if negative else v).replace("-", "−"), ha="center", va="center",
            fontsize=15, fontweight="bold")
    ax.text(x * 0.68, y * 0.68, str(v), ha="center", va="center", fontsize=11, color="#64748B")
ax.text(0, 0.1, "4 біти", ha="center", fontsize=15, fontweight="bold")
ax.text(0, -0.06, "всередині: без знака", ha="center", fontsize=11, color="#64748B")
ax.text(0, -0.22, "зовні: зі знаком", ha="center", fontsize=11)
ax.annotate("", xy=(0.24, 0.3), xytext=(-0.24, 0.3), arrowprops=dict(arrowstyle="-|>", color=INK, connectionstyle="arc3,rad=-0.5"))
ax.text(0, 0.45, "+1", ha="center", fontsize=13)
ax.text(0, -1.58, "за 0111 (7) іде 1000, тобто −8: це переповнення зі знаком", ha="center", fontsize=12)
save(fig, __file__)
