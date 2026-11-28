"""Схема 4: Token Bucket (TokenLimit = 5, +2 токени кожні 5 с)."""
import sys
from pathlib import Path
import matplotlib.pyplot as plt

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, save

fig, ax = plt.subplots(figsize=(11, 4.3))

# Кількість токенів у відрі (step-графік)
t = [0, 1.5, 1.5, 2.0, 2.0, 2.5, 2.5, 3.0, 3.0, 3.5, 3.5, 5.0, 5.0, 6.5, 6.5, 10.0, 10.0, 12.0]
tokens = [5, 5, 4, 4, 3, 3, 2, 2, 1, 1, 0, 0, 2, 2, 1, 1, 3, 3]

ax.step(t, tokens, where="post", color=ACCENT, lw=2.8, label="Токени у відрі")
ax.fill_between(t, tokens, step="post", color=BLUE, alpha=0.45)

# Горизонтальна межа TokenLimit
ax.axhline(5, color="#64748B", ls="--", lw=1.3)
ax.text(11.9, 5.15, "TokenLimit = 5 (максимум)", ha="right", fontsize=10.5, color="#475569", fontweight="bold")

# Події
ax.annotate("Burst: 5 запитів поспіль\n(усі 200 OK)", xy=(2.5, 2.5), xytext=(0.4, 1.1),
            fontsize=10.5, fontweight="bold", color="#16A34A",
            bbox=dict(fc=GREEN, ec="#16A34A", boxstyle="round,pad=0.3"),
            arrowprops=dict(arrowstyle="-|>", color="#16A34A", lw=1.5))

ax.scatter([4.2], [0], color="#DC2626", s=95, zorder=5)
ax.annotate("Відро порожнє -> 429", xy=(4.2, 0.12), xytext=(3.6, 2.0),
            fontsize=10.5, fontweight="bold", color="#DC2626",
            bbox=dict(fc=RED, ec="#DC2626", boxstyle="round,pad=0.3"),
            arrowprops=dict(arrowstyle="-|>", color="#DC2626", lw=1.5))

ax.annotate("+2 токени\n(t = 5 с)", xy=(5.0, 2.0), xytext=(5.5, 3.6),
            fontsize=10.5, fontweight="bold", color=ACCENT,
            bbox=dict(fc=BLUE, ec=ACCENT, boxstyle="round,pad=0.3"),
            arrowprops=dict(arrowstyle="-|>", color=ACCENT, lw=1.5))

ax.annotate("+2 токени\n(t = 10 с)", xy=(10.0, 3.0), xytext=(8.6, 4.1),
            fontsize=10.5, fontweight="bold", color=ACCENT,
            bbox=dict(fc=BLUE, ec=ACCENT, boxstyle="round,pad=0.3"),
            arrowprops=dict(arrowstyle="-|>", color=ACCENT, lw=1.5))

ax.set_xlim(0, 12.2)
ax.set_ylim(-0.4, 5.9)
ax.set_yticks([0, 1, 2, 3, 4, 5])
ax.set_xlabel("Час, секунди", fontsize=12, fontweight="bold")
ax.set_ylabel("Токени у відрі", fontsize=12, fontweight="bold")
ax.set_title("Token Bucket: накопичення, короткий burst і рівномірне поповнення",
             fontsize=13, fontweight="bold", pad=12)
ax.grid(axis="y", color="#E2E8F0", lw=1.0)
ax.spines["top"].set_visible(False)
ax.spines["right"].set_visible(False)

save(fig, __file__)
