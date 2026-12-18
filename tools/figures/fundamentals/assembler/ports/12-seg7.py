"""Сегменти та коди цифр. Значення PORTD виведені portlog для seg7.hex."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import canvas, plt, save  # noqa: E402

codes = [0x3F, 0x06, 0x5B, 0x4F, 0x66, 0x6D, 0x7D, 0x07, 0x7F, 0x6F]
fig, ax = canvas(11.5, 5.2)


def digit(x, y, w, h, mask, labels=False):
    t = w * 0.16
    half = h / 2
    segments = {  # біти 0..6: a..g
        "a": (x + t, y + h - t, w - 2 * t, t),
        "b": (x + w - t, y + half + t / 2, t, half - 1.5 * t),
        "c": (x + w - t, y + t, t, half - 1.5 * t),
        "d": (x + t, y, w - 2 * t, t),
        "e": (x, y + t, t, half - 1.5 * t),
        "f": (x, y + half + t / 2, t, half - 1.5 * t),
        "g": (x + t, y + half - t / 2, w - 2 * t, t),
    }
    for bit, (name, (sx, sy, sw, sh)) in enumerate(segments.items()):
        on = mask >> bit & 1
        ax.add_patch(plt.Rectangle((sx, sy), sw, sh, fc="#DC2626" if on else "#E2E8F0", ec="none"))
        if labels:
            cx, cy = sx + sw / 2, sy + sh / 2
            dx, dy = {"a": (0, 8), "b": (3.6, 0), "c": (3.6, 0), "d": (0, -8),
                      "e": (-3.6, 0), "f": (-3.6, 0), "g": (0, 7)}[name]
            ax.text(cx + dx, cy + dy, f"{name} = біт {bit}", ha="center" if dx == 0 else ("left" if dx > 0 else "right"),
                    va="center", fontsize=12)


digit(12, 22, 13, 56, 0x7F, labels=True)

for n, code in enumerate(codes):
    col, row = n % 5, n // 5
    x, y = 42 + col * 12, 58 - row * 46
    digit(x, y, 6.5, 30, code)
    ax.text(x + 3.25, y - 7, f"0x{code:02X}", ha="center", fontsize=12.5, family="DejaVu Sans Mono")

save(fig, __file__)
