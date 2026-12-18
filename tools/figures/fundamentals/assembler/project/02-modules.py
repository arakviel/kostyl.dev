"""Модулі проєкту rlebox і хто кого викликає."""
from matplotlib.patches import FancyBboxPatch
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(12, 6.2)

ax.add_patch(FancyBboxPatch((1, 66), 98, 31, boxstyle="round,pad=0.4,rounding_size=2", fc="#F8FAFC", ec="#94A3B8", lw=1.2, ls="--"))
ax.text(3, 93, "C++", fontsize=13, weight="bold", va="center")
box(ax, 4, 69, 21, 19, "main.cpp\nкоманди\npack і unpack", fc=BLUE, size=11.5)
box(ax, 29, 69, 21, 19, "repro.cpp\nмалі програми\nдля дебагера", fc=BLUE, size=11.5)
box(ax, 54, 69, 19, 19, "tests.cpp\n33 перевірки", fc=BLUE, size=11.5)
box(ax, 77, 69, 20, 19, "reference.cpp\nеталон", fc=GREY, size=11.5)
arrow(ax, 73.6, 78.5, 76.4, 78.5)

box(ax, 25, 36, 50, 15, "pack.asm: rb_pack, rb_unpack", fc=GREEN, size=12.5, weight="bold")
box(ax, 4, 3, 40, 15, "rle.asm: rb_encode, rb_decode", fc=GREEN, size=12)
box(ax, 56, 3, 40, 15, "adler.asm: rb_adler32", fc=GREEN, size=12)

arrow(ax, 50, 65.5, 50, 52.2)
ax.text(51.5, 59, "rb_pack, rb_unpack", ha="left", va="center", fontsize=11)
arrow(ax, 9, 65.5, 9, 19.2)
ax.text(10.5, 42, "тести та repro\nвикликають і\nокремі функції", ha="left", va="center", fontsize=10.5, linespacing=1.4)
arrow(ax, 91, 65.5, 91, 19.2)
ax.text(89.5, 42, "rb_adler32", ha="right", va="center", fontsize=10.5)
arrow(ax, 36, 35.5, 28, 19.2)
ax.text(24, 27, "rb_encode,\nrb_decode", ha="right", va="center", fontsize=11, linespacing=1.3)
arrow(ax, 64, 35.5, 72, 19.2)
ax.text(76, 27, "rb_adler32", ha="left", va="center", fontsize=11)
save(fig, __file__)
