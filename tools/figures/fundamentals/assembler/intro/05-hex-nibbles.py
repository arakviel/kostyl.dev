import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import *  # noqa: E402,F403

fig, ax = canvas(11, 3.2)
for i, (digit, bits, value) in enumerate([("2", "0010", 2), ("F", "1111", 15), ("3", "0011", 3), ("A", "1010", 10)]):
    x = 6 + i * 23
    color = [BLUE, GREEN, AMBER, RED][i]
    box(ax, x, 68, 19, 22, digit, fc=color, mono=True, size=24, weight="bold")
    arrow(ax, x + 9.5, 65, x + 9.5, 52)
    box(ax, x, 26, 19, 22, " ".join(bits), fc=color, mono=True, size=18)
    ax.text(x + 9.5, 16, f"значення {value}", ha="center", fontsize=12)
ax.text(50, 2, "0x2F3A = 0010 1111 0011 1010₂ : одна шістнадцяткова цифра замінює чотири біти", ha="center", fontsize=13)
save(fig, __file__)
