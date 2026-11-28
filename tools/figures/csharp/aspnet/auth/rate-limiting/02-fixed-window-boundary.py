"""Схема 2: Fixed Window та крайовий ефект (2x ліміту на межі вікна)."""
import sys
from pathlib import Path
import matplotlib.pyplot as plt
from matplotlib.patches import FancyBboxPatch

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, save

fig, ax = plt.subplots(figsize=(11, 4.2))
ax.set_xlim(0, 120)
ax.set_ylim(0, 10)
ax.axis("off")

# Два фіксованих вікна
ax.add_patch(FancyBboxPatch((4, 2.2), 54, 5.2, boxstyle="round,pad=0.2,rounding_size=0.8",
                            fc="#F8FAFC", ec="#94A3B8", lw=1.4))
ax.add_patch(FancyBboxPatch((62, 2.2), 54, 5.2, boxstyle="round,pad=0.2,rounding_size=0.8",
                            fc="#F8FAFC", ec="#94A3B8", lw=1.4))

ax.text(31, 8.2, "Вікно 1 (00:00 – 01:00)  |  ліміт: 5 запитів", ha="center",
        fontsize=12, fontweight="bold", color=INK)
ax.text(89, 8.2, "Вікно 2 (01:00 – 02:00)  |  ліміт: 5 запитів", ha="center",
        fontsize=12, fontweight="bold", color=INK)

# Червона зона крайового ефекту
ax.add_patch(FancyBboxPatch((41, 1.4), 38, 6.2, boxstyle="round,pad=0.1,rounding_size=0.6",
                            fc=RED, ec="#DC2626", lw=1.8, ls="--", alpha=0.55))

# Вертикальна межа вікон
ax.plot([60, 60], [1.2, 8.8], color="#DC2626", lw=2.2, ls=":")
ax.text(60, 0.5, "01:00 — лічильник скидається до 0", ha="center",
        fontsize=11, fontweight="bold", color="#DC2626")

# Запити в кінці вікна 1 (0:55..0:59)
for i in range(5):
    x = 44 + i * 2.8
    ax.bar(x, 3.6, width=1.8, bottom=2.6, color=ACCENT, edgecolor=INK, lw=1.0)
ax.text(50, 6.6, "5 запитів\n(00:55–00:59)", ha="center", va="bottom",
        fontsize=10, fontweight="bold", color=INK)

# Запити на початку вікна 2 (1:00..1:04)
for i in range(5):
    x = 64 + i * 2.8
    ax.bar(x, 3.6, width=1.8, bottom=2.6, color=ACCENT, edgecolor=INK, lw=1.0)
ax.text(70, 6.6, "5 запитів\n(01:00–01:04)", ha="center", va="bottom",
        fontsize=10, fontweight="bold", color=INK)

# Анотація крайового ефекту
ax.text(60, 9.3, "Крайовий ефект: 10 запитів за 10 секунд (удвічі більше ліміту!)",
        ha="center", fontsize=12.5, fontweight="bold", color="#DC2626",
        bbox=dict(fc=RED, ec="#DC2626", boxstyle="round,pad=0.35"))

# Порожній час
ax.text(22, 4.5, "спокій (0 запитів)", ha="center", fontsize=11, color="#64748B")
ax.text(98, 4.5, "наступний -> 429", ha="center", fontsize=11, fontweight="bold", color="#DC2626")

save(fig, __file__)
