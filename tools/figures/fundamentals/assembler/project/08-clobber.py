"""Як r10 втратив адресу info: значення з GDB."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(13, 4.4)
steps = [
    ("mov r10, r8", "r10 = 0x7FFFFFFFD490\nадреса info", GREEN),
    ("call rb_encode", "усередині\nmov r10d, 1", AMBER),
    ("повернення", "r10 = 4\nдовжина останньої серії", RED),
    ("mov [r10 + 8], rax", "запис за адресою 0xC\nSIGSEGV", RED),
]
w = 21
x = 2
for i, (code, note, color) in enumerate(steps):
    box(ax, x, 50, w, 22, code, fc=color, mono=True, size=11.5)
    ax.text(x + w / 2, 44, note, ha="center", va="top", fontsize=11.5, linespacing=1.4)
    if i:
        arrow(ax, x - 3.4, 61, x - 0.4, 61)
    x += w + 3.6
ax.text(2, 12, "rb_encode має право змінювати r10: це летючий регістр і в Windows x64, і в System V", fontsize=12, va="center")
save(fig, __file__)
