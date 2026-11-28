"""Схема 5: Concurrency Limiter (PermitLimit = 2, QueueLimit = 1)."""
import sys
from pathlib import Path
import matplotlib.pyplot as plt
from matplotlib.patches import FancyBboxPatch

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, save

fig, ax = plt.subplots(figsize=(11, 4.2))
ax.set_xlim(0, 3.2)
ax.set_ylim(0, 5.4)

def bar(y, x0, w, label, fc, ec):
    ax.add_patch(FancyBboxPatch((x0, y), w, 0.72, boxstyle="round,pad=0.02,rounding_size=0.08",
                                fc=fc, ec=ec, lw=1.6))
    ax.text(x0 + w / 2, y + 0.36, label, ha="center", va="center",
            fontsize=10.5, fontweight="bold", color=INK)

# Req 1 (0.0 -> 1.3s)
bar(3.9, 0.05, 1.3, "Req 1 (слот 1) -> 200 OK", GREEN, "#16A34A")
# Req 2 (0.1 -> 1.2s)
bar(2.8, 0.10, 1.1, "Req 2 (слот 2) -> 200 OK", GREEN, "#16A34A")
# Req 3 (0.15 -> 1.2s wait, then 1.2 -> 2.4s run)
bar(1.7, 0.15, 1.05, "Req 3: чекає в черзі", AMBER, "#D97706")
bar(1.7, 1.22, 1.25, "Req 3 (слот 2) -> 200 OK", BLUE, ACCENT)
# Req 4 (0.2s -> 429 immediately)
bar(0.6, 0.20, 1.15, "Req 4 -> 429 (черга повна)", RED, "#DC2626")

ax.axvline(1.2, color="#64748B", ls="--", lw=1.3)
ax.text(1.22, 4.85, "Req 2 завершив роботу ->\nслот 2 звільнився для Req 3",
        fontsize=10.5, fontweight="bold", color="#334155")

ax.set_xlabel("Час, секунди", fontsize=12, fontweight="bold")
ax.set_yticks([])
ax.set_title("Concurrency Limiter: максимум 2 активні запити + 1 у черзі",
             fontsize=13, fontweight="bold", pad=10)
ax.spines["top"].set_visible(False)
ax.spines["right"].set_visible(False)
ax.spines["left"].set_visible(False)
ax.grid(axis="x", color="#E2E8F0", lw=1.0)

save(fig, __file__)
