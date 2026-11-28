"""Схема 3: Sliding Window із сегментами (Window = 12 с, SegmentsPerWindow = 4)."""
import sys
from pathlib import Path
from matplotlib.patches import FancyBboxPatch

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save

fig, ax = canvas(11, 5.5)

ax.text(50, 95, "Sliding Window: Window = 12 с, SegmentsPerWindow = 4 (сегмент = 3 с), PermitLimit = 6",
        ha="center", fontsize=12, fontweight="bold", color=INK)

# Ряд 1: t = 0..12 c
ax.text(2, 74, "t = 12 с", fontsize=11.5, fontweight="bold", color=INK)
segs1 = [
    ("Сегмент 1\n0–3 с\n2 запити", BLUE),
    ("Сегмент 2\n3–6 с\n1 запит", BLUE),
    ("Сегмент 3\n6–9 с\n2 запити", BLUE),
    ("Сегмент 4\n9–12 с\n1 запит", BLUE),
    ("Сегмент 5\n12–15 с\n(ще не настав)", "#F8FAFC"),
]
for i, (txt, fc) in enumerate(segs1):
    x = 12 + i * 16.5
    ec = ACCENT if i < 4 else "#CBD5E1"
    ls = "-" if i < 4 else "--"
    box(ax, x, 62, 15, 22, txt, fc=fc, ec=ec, ls=ls, size=10)

ax.add_patch(FancyBboxPatch((11, 59.5), 66.5, 27, boxstyle="round,pad=0.2,rounding_size=2",
                            fc="none", ec=ACCENT, lw=2.2))
ax.text(44, 54.5, "Активне вікно (0–12 с): 2 + 1 + 2 + 1 = 6 / 6  ->  ліміт вичерпано",
        ha="center", fontsize=10.5, fontweight="bold", color=ACCENT)

# Стрілка переходу (без перекриття тексту)
arrow(ax, 50, 51, 50, 38)
ax.text(52, 44.5, "минуло 3 секунди (вікно зсунулося на 1 сегмент)",
        ha="left", va="center", fontsize=10.5, color=INK,
        bbox=dict(fc="white", ec="none", pad=1.5))

# Ряд 2: t = 15 c
ax.text(2, 21, "t = 15 с", fontsize=11.5, fontweight="bold", color=INK)
segs2 = [
    ("Сегмент 1\n0–3 с\n(випав: -2)", GREY),
    ("Сегмент 2\n3–6 с\n1 запит", BLUE),
    ("Сегмент 3\n6–9 с\n2 запити", BLUE),
    ("Сегмент 4\n9–12 с\n1 запит", BLUE),
    ("Сегмент 5\n12–15 с\n+2 вільні!", GREEN),
]
for i, (txt, fc) in enumerate(segs2):
    x = 12 + i * 16.5
    ec = "#94A3B8" if i == 0 else ("#16A34A" if i == 4 else ACCENT)
    ls = "--" if i == 0 else "-"
    box(ax, x, 10, 15, 22, txt, fc=fc, ec=ec, ls=ls, size=10)

ax.add_patch(FancyBboxPatch((27.5, 7.5), 66.5, 27, boxstyle="round,pad=0.2,rounding_size=2",
                            fc="none", ec="#16A34A", lw=2.2))
ax.text(60.5, 2, "Активне вікно (3–15 с): 1 + 2 + 1 = 4 / 6  ->  доступно рівно 2 нових запити",
        ha="center", fontsize=10.5, fontweight="bold", color="#16A34A")

save(fig, __file__)
