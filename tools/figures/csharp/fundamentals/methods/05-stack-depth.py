"""Скільки рекурсивних викликів витримує стек 8 МБ залежно від розміру кадру (practice/stack-depth.cs).

Дані з реального запуску на Apple M4 Pro, .NET 10.0.404, головний потік macOS:
Debug:   0 локальних змінних 261 101, 4 — 104 441, 16 — 47 473 кадрів;
Release: 0 локальних змінних 261 102, 4 — 130 551, 16 — 52 221 кадрів.
"""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
import matplotlib.pyplot as plt  # noqa: E402

from _style import INK, save  # noqa: E402

CATS = ["Dive0: параметр n", "Dive1: n і ще 4 long", "Dive2: n і ще 16 long"]
DEBUG = [261101, 104441, 47473]
RELEASE = [261102, 130551, 52221]
C_DEBUG, C_RELEASE, MUTED = "#D97706", "#2563EB", "#475569"
fig, ax = plt.subplots(figsize=(11, 4.4))
h = 0.3
for k, (d, r) in enumerate(zip(DEBUG, RELEASE)):
    for value, dy, color in [(d, -h / 2 - 0.02, C_DEBUG), (r, h / 2 + 0.02, C_RELEASE)]:
        ax.barh(k + dy, value, height=h, color=color)
        ax.text(value + 4000, k + dy, f"{value:,}".replace(",", " "), va="center", fontsize=12, color=INK)
ax.set_yticks(range(3), CATS, fontsize=12.5)
ax.set_ylim(2.5, -0.6)
ax.set_xlim(0, 310000)
ax.set_xticks([0, 100000, 200000, 300000], ["0", "100 000", "200 000", "300 000"], fontsize=11.5, color=MUTED)
ax.grid(axis="x", color="#E2E8F0", lw=1)
ax.set_axisbelow(True)
for s in ["top", "right", "left"]:
    ax.spines[s].set_visible(False)
ax.spines["bottom"].set_color("#CBD5E1")
ax.tick_params(length=0)
ax.set_title("кількість вкладених викликів до Stack overflow (стек головного потоку 8 МБ)", fontsize=13, color=MUTED,
             loc="left", pad=28)
for x, label, color in [(0.0, "Debug", C_DEBUG), (0.12, "Release (-c Release)", C_RELEASE)]:
    ax.add_patch(plt.Rectangle((x, 1.035), 0.018, 0.045, transform=ax.transAxes, fc=color, ec="none", clip_on=False))
    ax.text(x + 0.026, 1.057, label, transform=ax.transAxes, va="center", fontsize=12, color=INK)
save(fig, __file__)
