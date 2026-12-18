"""Таймер 1 у режимі CTC: лічильник росте до OCR1A і починає з нуля."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import *  # noqa: F403

fig, axes = plt.subplots(2, 1, figsize=(11, 4.8), height_ratios=[3, 1], sharex=True)
top, low = axes
t = [0, 500, 500, 1000, 1000, 1500, 1500, 1900]
v = [0, 31249, 0, 31249, 0, 31249, 0, 31249 * 0.8]
top.plot(t, v, color=ACCENT, lw=2.2)
top.axhline(31249, color="#DC2626", lw=1.4, ls="--")
top.text(20, 33200, "OCR1A = 31249: тут збіг, прапорець OCF1A, переривання", color="#DC2626", fontsize=12)
top.set_ylim(0, 38000)
top.set_yticks([0, 15625, 31249])
top.set_ylabel("TCNT1")
for x in (500, 1000, 1500):
    top.axvline(x, color="#94A3B8", lw=0.9, ls=":")
    low.axvline(x, color="#94A3B8", lw=0.9, ls=":")
low.step([0, 500, 1000, 1500, 1900], [0, 1, 0, 1, 1], where="post", color="#16A34A", lw=2.2)
low.set_ylim(-0.3, 1.4)
low.set_yticks([0, 1], ["0", "1"])
low.set_ylabel("PB5")
low.set_xticks([0, 500, 1000, 1500])
low.set_xlabel("час, мс (тік таймера 16 мкс = 256 тактів)")
for a in axes:
    a.spines[["top", "right"]].set_visible(False)
fig.tight_layout()
save(fig, __file__)
