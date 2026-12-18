"""Рядок C++ у пам'яті: байти символів і нуль у кінці."""
import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import *  # noqa: E402,F403

fig, ax = canvas(11.5, 3.6)
text = "Hi 42"
for i, ch in enumerate(text + "\0"):
    x = 14 + i * 13
    end = ch == "\0"
    shown = "кінець" if end else ("пробіл" if ch == " " else f"'{ch}'")
    box(ax, x, 38, 11.5, 24, f"{ord(ch):02X}", fc=AMBER if end else (GREEN if ch.isdigit() else BLUE), mono=True, size=18)
    ax.text(x + 5.75, 73, shown, ha="center", fontsize=13)
    ax.text(x + 5.75, 26, f"+{i}", ha="center", fontsize=12.5, fontfamily="DejaVu Sans Mono")
ax.text(6, 50, "text", ha="center", va="center", fontsize=14, fontfamily="DejaVu Sans Mono")
arrow(ax, 9.5, 50, 13, 50)
ax.text(52, 7, "функція отримує лише адресу першого байта; довжину визначає байт 00", ha="center", fontsize=13.5)
save(fig, __file__)
