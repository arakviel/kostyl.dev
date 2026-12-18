"""Поля кольору 0x00RRGGBB (значення 16744448 = 0x00FF8000 з прикладу rgb-unpack)."""
from _grid import *  # noqa: F403

fig, ax = grid(30, 9.6, 0.44)
fields = [("не використано", "00", GREY, "31–24"), ("R (червоний)", "FF", RED, "23–16"),
          ("G (зелений)", "80", GREEN, "15–8"), ("B (синій)", "00", BLUE, "7–0")]
text(ax, 0.3, 8.9, "колір 16744448 = 0x00FF8000", size=15, weight="bold")
for i, (name, value, fc, rng) in enumerate(fields):
    x = 0.6 + i * 7.2
    cell(ax, x, 6.0, value, fc=fc, w=7.2, h=1.4, size=19)
    text(ax, x + 3.6, 7.9, name, size=13, ha="center")
    text(ax, x + 3.6, 5.5, f"біти {rng}", size=12, ha="center", color=MUTED)
rows = [("R:", "shr на 16, потім and 0xFF", "FF = 255"),
        ("G:", "shr на 8, потім and 0xFF", "80 = 128"),
        ("B:", "лише and 0xFF", "00 = 0")]
for k, (name, how, res) in enumerate(rows):
    y = 3.9 - k * 1.3
    text(ax, 0.6, y, name, size=15, weight="bold", mono=True)
    text(ax, 2.6, y, how, size=14)
    text(ax, 16.0, y, "→  " + res, size=14, mono=True)
save(fig, __file__)
