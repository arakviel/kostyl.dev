"""cmp: віднімання без запису результату; jcc читає прапорці."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import *  # noqa: E402,F403

fig, ax = canvas(11, 4.2)
box(ax, 1, 68, 14, 17, "RAX\n3", fc=BLUE, mono=True, size=14)
box(ax, 1, 38, 14, 17, "RDX\n10", fc=BLUE, mono=True, size=14)
box(ax, 25, 42, 22, 40, "cmp rax, rdx\n\nобчислює\nRAX − RDX", fc=AMBER, size=13)
arrow(ax, 16, 76, 24, 67)
arrow(ax, 16, 46, 24, 56)
box(ax, 60, 72, 37, 17, "результат −7\nнікуди не записується", fc="white", ls="--", size=12.5)
box(ax, 60, 36, 37, 22, "прапорці в RFLAGS\nZF = 0   SF = 1\nCF = 1   OF = 0", fc=GREEN, size=13)
arrow(ax, 48, 68, 59, 79, ls="--", color="#94A3B8")
arrow(ax, 48, 56, 59, 48)
box(ax, 25, 4, 22, 17, "jl менше\nSF ≠ OF?", fc=GREY, mono=True, size=13)
arrow(ax, 70, 35, 49, 16)
ax.text(64, 17, "наступна інструкція\nчитає прапорці та вирішує,\nкуди йти далі", ha="left", va="center", fontsize=12)
save(fig, __file__)
