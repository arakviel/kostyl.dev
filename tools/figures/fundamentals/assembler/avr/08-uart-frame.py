"""Кадр UART 8N1 для літери A на швидкості 9600."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import *  # noqa: F403

fig, ax = plt.subplots(figsize=(11, 3.4))
bits = [("спокій", 1), ("старт", 0)] + [(f"D{i}", 0x41 >> i & 1) for i in range(8)] + [("стоп", 1), ("спокій", 1)]
levels = [b for _, b in bits]
ax.step(range(len(levels) + 1), levels + [levels[-1]], where="post", color=ACCENT, lw=2.6)
for i, (name, level) in enumerate(bits):
    fill = AMBER if name in ("старт", "стоп") else GREEN if name.startswith("D") else GREY
    ax.add_patch(Rectangle((i, -0.75), 1, 0.45, fc=fill, ec=INK, lw=1))
    ax.text(i + 0.5, -0.525, name, ha="center", va="center", fontsize=11.5)
    if 1 <= i <= 10:
        ax.text(i + 0.5, level + 0.13, str(level), ha="center", fontsize=13, fontfamily="DejaVu Sans Mono")
    ax.axvline(i, color="#CBD5E1", lw=0.8, ls=":")
ax.annotate("", xy=(3, 1.55), xytext=(2, 1.55), arrowprops=dict(arrowstyle="<->", color=INK))
ax.text(2.5, 1.67, "104 мкс", ha="center", fontsize=12)
ax.text(7, 1.67, "'A' = 0x41 = 0100 0001, молодший біт першим", ha="center", fontsize=12.5)
ax.set_xlim(0, len(bits))
ax.set_ylim(-0.85, 2.0)
ax.axis("off")
save(fig, __file__)
