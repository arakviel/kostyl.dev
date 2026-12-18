import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import *  # noqa: E402,F403

fig, ax = canvas(11, 3.4)
bits = "00101101"
for i, bit in enumerate(bits):
    x = 4 + i * 11.6
    weight = 2 ** (7 - i)
    ax.text(x + 5, 90, f"біт {7 - i}", ha="center", fontsize=11)
    box(ax, x, 56, 10, 24, bit, fc=GREEN if bit == "1" else GREY, mono=True, size=22)
    ax.text(x + 5, 44, f"2{'⁰¹²³⁴⁵⁶⁷'[7 - i]} = {weight}", ha="center", fontsize=13)
    ax.text(x + 5, 29, str(weight) if bit == "1" else "0", ha="center", fontsize=15,
            color=INK if bit == "1" else "#94A3B8", fontweight="bold" if bit == "1" else "normal")
ax.text(50, 8, "00101101₂ = 32 + 8 + 4 + 1 = 45₁₀", ha="center", fontsize=15, fontweight="bold")
save(fig, __file__)
