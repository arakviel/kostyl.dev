"""Ілюстративний графік 3-річної кумулятивної вартості володіння (TCO) для 4 підходів.

Запуск:
    uv run --python 3.13 --with matplotlib --with numpy python3 tools/figures/cms/production-cms/cms-fundamentals/plot_tco.py
"""
from pathlib import Path
import matplotlib.pyplot as plt
import numpy as np

OUT = Path("/Users/arakviel/Work/kostyl.dev/public/images/cms/production-cms/cms-fundamentals/02-tco-3year-cost-curve.png")
OUT.parent.mkdir(parents=True, exist_ok=True)

months = np.arange(0, 37)

# Ілюстративна модель витрат (тис. USD) для середнього порталу (10 редакторів, каталог, 2 мови, інтеграція API)
# Старт (місяць 0) + щомісячна підтримка/хостинг/ліцензії/зміни
saas = 2.0 + 1.15 * months + 0.032 * (months ** 2)   # зростає через ліміти трафіку, seats і обхід обмежень
wp_legacy = 4.0 + 1.25 * months + np.where(months >= 14, 3.5, 0) + np.where(months >= 26, 4.0, 0)  # рефакторинг/інциденти плагінів
payload3 = 8.0 + 0.65 * months                        # вищий старт, але передбачувана підтримка й MIT-ліцензія
custom = 28.0 + 1.40 * months                         # розробка власної адмінки, auth, медіа, редактора

plt.rcParams.update({
    "font.family": "DejaVu Sans",
    "axes.edgecolor": "#CBD5E1",
    "axes.linewidth": 1.0,
})

fig, ax = plt.subplots(figsize=(11.2, 5.8), dpi=200)
fig.patch.set_facecolor("#FFFFFF")
ax.set_facecolor("#F8FAFC")

ax.plot(months, custom, color="#DC2626", linewidth=2.8, linestyle="--", label="Власний фреймворк із нуля (без CMS)")
ax.plot(months, saas, color="#D97706", linewidth=2.8, label="SaaS-конструктор (тарифи, seats, ліміти)")
ax.plot(months, wp_legacy, color="#7C3AED", linewidth=2.8, label="Спадковий моноліт (WordPress + плагіни)")
ax.plot(months, payload3, color="#2563EB", linewidth=3.4, label="Code-first: Payload CMS 3 + Next.js 16 (MIT)")

# Точна точка перетину Payload 3 та WordPress (8 + 0.65m = 4 + 1.25m => m ≈ 6.67 міс.)
cross_m = (8.0 - 4.0) / (1.25 - 0.65)
cross_y = 8.0 + 0.65 * cross_m
ax.scatter([cross_m], [cross_y], color="#2563EB", s=60, zorder=5)
ax.annotate(f"Точка перетину\nз WP ≈ {round(cross_m)} міс.", xy=(cross_m, cross_y), xytext=(10.5, 4.8),
            fontsize=8.5, fontweight="bold", color="#1E3A8A",
            arrowprops=dict(arrowstyle="->", color="#2563EB", lw=1.3),
            bbox=dict(boxstyle="round,pad=0.35", facecolor="#EFF6FF", edgecolor="#93C5FD"))

ax.set_xlim(0, 36)
ax.set_ylim(0, 86)
ax.set_xticks([0, 6, 12, 18, 24, 30, 36])
ax.set_xticklabels(["0 міс.", "6 міс.", "1 рік", "1.5 року", "2 роки", "2.5 року", "3 роки"], fontsize=9.5, color="#334155")
ax.set_yticks(np.arange(0, 90, 10))
ax.set_yticklabels([f"${v}k" for v in np.arange(0, 90, 10)], fontsize=9.5, color="#334155")
ax.grid(True, linestyle=":", linewidth=0.9, color="#CBD5E1", alpha=0.9)

ax.set_title("Ілюстративна модель кумулятивної вартості володіння (TCO, 3 роки)", fontsize=14, fontweight="bold", color="#0F172A", pad=16, loc="left")
ax.text(0.0, 1.01, "Середній контентно-освітній портал: 10 редакторів, каталог, 2 мови, API-інтеграція (умовні одиниці оцінки, не ринковий прайс)",
        transform=ax.transAxes, fontsize=9, color="#64748B")

ax.set_xlabel("Горизонт експлуатації проєкту", fontsize=10, fontweight="bold", color="#334155", labelpad=8)
ax.set_ylabel("Сукупні витрати (тис. USD)", fontsize=10, fontweight="bold", color="#334155", labelpad=8)

# Підписи фінальних значень на 36 місяці
endpoints = [
    (custom[-1], "#DC2626", f"~${custom[-1]:.0f}k"),
    (saas[-1], "#D97706", f"~${saas[-1]:.0f}k"),
    (wp_legacy[-1], "#7C3AED", f"~${wp_legacy[-1]:.0f}k"),
    (payload3[-1], "#2563EB", f"~${payload3[-1]:.0f}k"),
]
for y, col, txt in endpoints:
    ax.text(36.4, y, txt, color=col, fontsize=9, fontweight="bold", va="center")

ax.spines["top"].set_visible(False)
ax.spines["right"].set_visible(False)

ax.legend(loc="upper left", frameon=True, facecolor="#FFFFFF", edgecolor="#CBD5E1", fontsize=9.2)
plt.tight_layout(rect=[0, 0, 0.96, 0.97])
fig.savefig(OUT, dpi=200)
print("Saved", OUT)
