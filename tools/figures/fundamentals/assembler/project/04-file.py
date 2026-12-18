"""Файл .rlb: заголовок із 24 байтів і дані. Байти — з реального запуску."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(12.5, 5.4)

ax.text(2, 96, "заголовок: 24 байти, їх записує і читає C++", fontsize=12.5, weight="bold", va="center")
head = [
    ("ознака RLB1", "52 4C 42 31", "", 4, GREY, 0),
    ("контрольна сума", "C7 55 07 BB", "0xBB0755C7", 4, AMBER, 4),
    ("розмір оригіналу", "40 06 00 00\n00 00 00 00", "1600", 8, BLUE, 8),
    ("розмір даних", "0E 00 00 00\n00 00 00 00", "14", 8, GREEN, 16),
]
unit, x0 = 3.95, 2.0
for title, hexv, value, size, color, off in head:
    x = x0 + off * unit
    w = size * unit - 0.8
    box(ax, x, 62, w, 20, hexv, fc=color, mono=True, size=11.5)
    ax.text(x + w / 2, 85, title, ha="center", va="bottom", fontsize=11)
    ax.text(x + w / 2, 50, f"+{off}", ha="center", fontsize=10.5, family="DejaVu Sans Mono", va="top", color="#475569")
    if value:
        ax.text(x + w / 2, 59, value, ha="center", va="top", fontsize=11.5)

ax.text(2, 36, "дані з +24: сім пар (кількість, байт), разом 14 байтів", fontsize=12.5, weight="bold", va="center")
pairs = [("FF 00", "255 × 00"), ("FF 00", "255 × 00"), ("FF 00", "255 × 00"), ("EB 00", "235 × 00"),
         ("FF FF", "255 × FF"), ("FF FF", "255 × FF"), ("5A FF", "90 × FF")]
pw = 12.3
for i, (b, m) in enumerate(pairs):
    x = 2 + i * (pw + 1.3)
    box(ax, x, 12, pw, 15, b, fc=BLUE if i < 4 else GREEN, mono=True, size=12)
    ax.text(x + pw / 2, 9, m, ha="center", va="top", fontsize=10.5)
save(fig, __file__)
