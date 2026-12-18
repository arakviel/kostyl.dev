"""Коло 8-бітних значень: де виникають CF і OF."""
import math

from _grid import *  # noqa: F403

fig, ax = grid(20, 14, 0.5)
cx, cy, r = 10, 7, 4.6
ax.add_patch(plt.Circle((cx, cy), r, fill=False, ec=INK, lw=2))
for u in range(0, 256, 32):
    pass
marks = [0, 32, 64, 96, 127, 128, 160, 192, 224, 255]
angle = {u: math.pi / 2 - 2 * math.pi * u / 256 for u in range(256)}
# 127/128 та 255/0 розсуваємо, щоб підписи не злипалися
for u, d in ((127, 0.16), (128, -0.16), (255, 0.12), (0, -0.12)):
    angle[u] += d
for u in marks:
    t = angle[u]
    ax.plot([cx + (r - 0.18) * math.cos(t), cx + (r + 0.18) * math.cos(t)],
            [cy + (r - 0.18) * math.sin(t), cy + (r + 0.18) * math.sin(t)], color=INK, lw=2)
    signed = u - 256 if u > 127 else u
    text(ax, cx + (r + 0.95) * math.cos(t), cy + (r + 0.8) * math.sin(t), str(u), size=13, ha="center",
         color=BLUE_INK, mono=True, weight="bold")
    text(ax, cx + (r - 1.0) * math.cos(t), cy + (r - 0.85) * math.sin(t), str(signed).replace("-", "−"), size=13,
         ha="center", color=GREEN_INK, mono=True, weight="bold")
for t, color in ((math.pi / 2, RED_INK), (-math.pi / 2, "#B45309")):
    ax.plot([cx, cx], [cy + (r - 0.5) * math.sin(t), cy + (r + 0.9) * math.sin(t)], color=color, lw=3)
text(ax, cx, cy + 1.0, "зовні — без знака", size=13, ha="center", color=BLUE_INK)
text(ax, cx, cy + 0.2, "усередині — зі знаком", size=13, ha="center", color=GREEN_INK)
text(ax, cx, cy - 0.9, "add іде за годинниковою,\nsub — проти", size=12, ha="center", color=MUTED)
text(ax, 13.2, 13.2, "перехід 255 ↔ 0:\nCF = 1 (без знака не вмістилося)", size=13, color=RED_INK)
arrow(ax, (13.1, 13.1), (10.2, 12.45), color=RED_INK, rad=0.15)
text(ax, 13.2, 0.8, "перехід 127 ↔ −128:\nOF = 1 (зі знаком не вмістилося)", size=13, color="#B45309")
arrow(ax, (13.1, 0.9), (10.2, 1.55), color="#B45309", rad=-0.15)
save(fig, __file__)
