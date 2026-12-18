"""Слоти параметрів функції calc(long long n, double x, long long k, double y)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, INK, box, canvas, save  # noqa: E402

fig, ax = canvas(12, 4.6)
ax.text(1, 94, "calc(long long n, double x, long long k, double y)", fontsize=13.5, fontfamily="DejaVu Sans Mono", va="center")

# Windows: слот = номер параметра
ax.text(1, 76, "Windows x64: слот дорівнює номеру параметра (сірі регістри не використано)", fontsize=13, weight="bold", va="center")
for i, (label, ints, flt) in enumerate([("n", "RCX", "XMM0"), ("x", "RDX", "XMM1"), ("k", "R8", "XMM2"), ("y", "R9", "XMM3")]):
    x = 8 + i * 22
    ax.text(x + 9, 66, f"слот {i + 1}: {label}", ha="center", fontsize=12.5, va="center")
    used_int = label in ("n", "k")
    box(ax, x, 49, 8.5, 12, ints, fc=BLUE if used_int else GREY, mono=True, size=11.5, alpha=1 if used_int else 0.55)
    box(ax, x + 9.5, 49, 8.5, 12, flt, fc=GREEN if not used_int else GREY, mono=True, size=11.5, alpha=1 if not used_int else 0.55)

ax.text(1, 34, "System V: цілі й дійсні лічильники окремі", fontsize=13, weight="bold", va="center")
cells = [("n", "RDI", BLUE), ("k", "RSI", BLUE), ("x", "XMM0", GREEN), ("y", "XMM1", GREEN)]
for i, (label, reg, color) in enumerate(cells):
    x = 8 + i * 22
    ax.text(x + 9, 24, f"{label}", ha="center", fontsize=12.5, va="center")
    box(ax, x, 7, 18, 12, reg, fc=color, mono=True, size=12)
save(fig, __file__)
