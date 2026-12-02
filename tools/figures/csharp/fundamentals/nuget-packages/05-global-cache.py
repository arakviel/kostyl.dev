"""Один кеш пакетів на машині для всіх проєктів."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(13, 5)
for i, (name, pk) in enumerate([("app-a", "Humanizer.Core 3.0.10"), ("app-b", "Humanizer.Core 3.0.10"),
                                ("uk-app", "Humanizer.Core.uk 3.0.10")]):
    y = 72 - i * 28
    box(ax, 2, y, 22, 16, f"{name}\nobj/project.assets.json", fc=GREY, size=11, mono=True)
    arrow(ax, 24, y + 8, 46, 56 if i == 0 else (50 if i == 1 else 28), color="#475569")
box(ax, 46, 6, 52, 88, "", fc="#F8FAFC", lw=1.6)
ax.text(72, 88, "~/.nuget/packages/", fontsize=14, fontfamily="DejaVu Sans Mono", ha="center", fontweight="bold")
box(ax, 50, 56, 44, 20, "humanizer.core/3.0.10/\n  lib/net10.0/Humanizer.dll", fc=GREEN, size=11.5, mono=True, align="left")
box(ax, 50, 28, 44, 20, "humanizer.core.uk/3.0.10/\n  lib/net10.0/…", fc=BLUE, size=11.5, mono=True, align="left")
ax.text(72, 16, "Пакет скачується один раз, а проєкти\nпосилаються на файли з кеша", fontsize=12, ha="center", va="center")
save(fig, __file__)
