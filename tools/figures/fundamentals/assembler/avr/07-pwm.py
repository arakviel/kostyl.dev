"""Fast PWM таймера 0: три значення OCR0A."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import *  # noqa: F403

fig, axes = plt.subplots(4, 1, figsize=(11, 6), height_ratios=[2.2, 1, 1, 1], sharex=True)
period = 1.024  # мс: 256 тіків по 4 мкс
top = axes[0]
for i in range(3):
    top.plot([i * period, (i + 1) * period], [0, 255], color=ACCENT, lw=2.2)
    top.plot([(i + 1) * period, (i + 1) * period], [255, 0], color=ACCENT, lw=1, ls=":")
for level, color in ((63, "#16A34A"), (127, "#D97706"), (191, "#DC2626")):
    top.axhline(level, color=color, lw=1.2, ls="--")
top.set_yticks([0, 63, 127, 191, 255])
top.set_ylabel("TCNT0")
for a, level, color in zip(axes[1:], (63, 127, 191), ("#16A34A", "#D97706", "#DC2626")):
    xs, ys = [], []
    for i in range(3):
        start = i * period
        high = (level + 1) * 0.004
        xs += [start, start + high, start + period]
        ys += [1, 0, 0]
    a.step(xs, ys, where="post", color=color, lw=2.2)
    a.fill_between(xs, ys, step="post", color=color, alpha=0.15)
    a.set_ylim(-0.25, 1.35)
    a.set_yticks([])
    a.set_ylabel(f"OCR0A\n{level}", rotation=0, ha="right", va="center")
    a.text(3 * period + 0.04, 0.5, f"{(level + 1) / 256:.0%}", va="center", fontsize=13, color=color)
axes[-1].set_xticks([0, period, 2 * period, 3 * period], ["0", "1,024", "2,048", "3,072"])
axes[-1].set_xlabel("час, мс; на виводі OC0A (PD6)")
axes[-1].set_xlim(0, 3 * period)
for a in axes:
    a.spines[["top", "right"]].set_visible(False)
fig.tight_layout()
save(fig, __file__)
