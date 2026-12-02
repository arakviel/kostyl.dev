"""Транзитивні залежності й конфлікт «nearest wins» (uk-app і errors/downgrade-app)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, RED, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(13, 5.2)
ax.text(24, 96, "Транзитивна залежність", fontsize=14, fontweight="bold", ha="center")
box(ax, 4, 66, 40, 14, "uk-app (проєкт)", fc=GREY, size=13)
box(ax, 4, 38, 40, 14, "Humanizer.Core.uk 3.0.10", fc=GREEN, size=13, mono=True)
box(ax, 4, 10, 40, 14, "Humanizer.Core 3.0.10", fc=BLUE, size=13, mono=True)
arrow(ax, 24, 66, 24, 53)
ax.text(26, 59.5, "прямо", fontsize=11, va="center")
arrow(ax, 24, 38, 24, 25)
ax.text(26, 31.5, "залежить від", fontsize=11, va="center")
ax.text(24, 3, "Humanizer.Core прийшов як транзитивна залежність", fontsize=11, color="#475569", ha="center")

ax.plot([52, 52], [4, 96], color="#CBD5E1", lw=1.2)
ax.text(76, 96, "Конфлікт версій: NU1605", fontsize=14, fontweight="bold", ha="center")
box(ax, 56, 66, 40, 14, "downgrade-app", fc=GREY, size=13)
box(ax, 54, 38, 20, 16, "Serilog.Sinks\n.Console 6.0.0", fc=GREEN, size=10.5, mono=True)
box(ax, 78, 38, 20, 16, "Serilog\n3.1.1", fc=AMBER, size=11, mono=True)
box(ax, 54, 8, 44, 14, "Serilog >= 4.0.0 (вимога пакета)", fc=RED, size=11.5, mono=True)
arrow(ax, 68, 66, 64, 55)
arrow(ax, 84, 66, 88, 55)
arrow(ax, 64, 38, 70, 23)
ax.text(71, 31, "вимагає", fontsize=10.5, ha="left", va="center")
ax.text(88, 28, "прямо: 3.1.1\n< 4.0.0", fontsize=11, ha="center", va="center", color="#B91C1C")
save(fig, __file__)
