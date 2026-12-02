"""Діапазони версій і що обирає restore (реальні результати з local sample: Humanizer.Core)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from matplotlib.patches import Rectangle  # noqa: E402

from _style import AMBER, BLUE, GREEN, GREY, INK, RED, canvas, save  # noqa: E402

VERSIONS = ["2.14.1", "3.0.1", "3.0.8", "3.0.10"]
X = {v: 50 + i * 14 for i, v in enumerate(VERSIONS)}
# (запис у csproj, діапазон як від x1 до x2, результат, колір, примітка)
ROWS = [
    ("3.0.0", (X["3.0.1"], X["3.0.10"] + 2), "3.0.1", GREEN, "3.0.0 немає на nuget.org, береться найнижча з >= 3.0.0"),
    ("[3.0.0]", None, "NU1102", RED, "рівно 3.0.0, а її немає"),
    ("[2.14,3.0.0)", (X["2.14.1"], X["2.14.1"] + 4), "2.14.1", GREEN, "найнижча в діапазоні"),
    ("2.14.*", (X["2.14.1"], X["2.14.1"] + 4), "2.14.1", AMBER, "floating: найвища з 2.14.x"),
    ("3.*", (X["3.0.1"], X["3.0.10"] + 2), "3.0.10", AMBER, "floating: найвища з 3.x"),
]
fig, ax = canvas(13, 5.4)
ax.text(1, 96, "Запис у .csproj", fontsize=13, fontweight="bold")
ax.text(52, 96, "опубліковані версії Humanizer.Core", fontsize=13, fontweight="bold")
ax.text(1, 1, "Версія без дужок — це «не нижче». Із кількох підходящих restore бере найнижчу;"
        " floating (*) бере найвищу.", fontsize=12, color="#475569")
for v, x in X.items():
    ax.text(x, 88, v, ha="center", fontsize=11.5, fontfamily="DejaVu Sans Mono")
for i, (spec, span, res, color, note) in enumerate(ROWS):
    y = 74 - i * 14
    ax.text(1, y, spec, fontsize=13.5, fontfamily="DejaVu Sans Mono", va="center")
    ax.plot([X[VERSIONS[0]] - 5, X['3.0.10'] + 4], [y, y], color="#CBD5E1", lw=1, zorder=0)
    for v, x in X.items():
        ax.plot([x], [y], "o", color="#94A3B8", ms=7, zorder=1)
    if span:
        ax.add_patch(Rectangle((span[0] - 2, y - 3), span[1] - span[0] + 4, 6, fc=BLUE, ec="#2563EB", lw=1.2, zorder=0.5))
    ax.text(26, y, res, fontsize=13.5, fontweight="bold", va="center",
            bbox=dict(fc=color, ec=INK, boxstyle="round,pad=0.3", lw=1))
    ax.text(26, y - 6.2, note, fontsize=9.5, color="#475569", va="center")
save(fig, __file__)
