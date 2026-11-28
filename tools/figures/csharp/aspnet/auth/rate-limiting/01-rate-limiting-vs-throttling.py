"""Схема 1: Rate Limiting (QueueLimit = 0) vs Throttling (QueueLimit > 0)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save

fig, ax = canvas(11, 5.2)

# Заголовок верхньої гілки: Rate Limiting
ax.text(3, 92, "Rate Limiting (QueueLimit = 0): миттєва відмова 429",
        fontsize=13, fontweight="bold", color=INK)

# Вхідні запити зверху
for i, label in enumerate(["R1", "R2", "R3", "R4", "R5"]):
    x = 3 + i * 7.5
    fc = BLUE if i < 3 else RED
    box(ax, x, 73, 6.2, 11, label, fc=fc, mono=True, size=11, weight="bold")

arrow(ax, 41, 78.5, 48, 78.5)
box(ax, 49, 70, 18, 17, "RateLimiter\nPermitLimit = 3\nQueueLimit = 0", fc=GREY, size=10.5, weight="bold")

arrow(ax, 67.5, 82, 71.5, 84, color="#16A34A")
box(ax, 72, 79, 26, 10, "R1, R2, R3 -> 200 OK", fc=GREEN, ec="#16A34A", size=9.8, weight="bold")

arrow(ax, 67.5, 74, 71.5, 71, color="#DC2626")
box(ax, 72, 65, 26, 10, "R4, R5 -> 429 одразу", fc=RED, ec="#DC2626", size=9.8, weight="bold")

# Розділювач
ax.plot([2, 98], [55, 55], color="#CBD5E1", lw=1.2, ls="--")

# Нижня гілка: Throttling
ax.text(3, 47, "Throttling (QueueLimit = 2): надлишкові чекають у черзі",
        fontsize=13, fontweight="bold", color=INK)

for i, label in enumerate(["R1", "R2", "R3", "R4", "R5", "R6"]):
    x = 3 + i * 6.4
    fc = BLUE if i < 3 else (AMBER if i < 5 else RED)
    box(ax, x, 26, 5.4, 11, label, fc=fc, mono=True, size=10.5, weight="bold")

arrow(ax, 42, 31.5, 48, 31.5)
box(ax, 49, 21, 18, 20, "RateLimiter\nPermitLimit = 3\nQueueLimit = 2", fc=GREY, size=10.5, weight="bold")

arrow(ax, 67.5, 37, 71.5, 39, color="#16A34A")
box(ax, 72, 35, 26, 8.5, "R1..R3 -> 200 одразу", fc=GREEN, ec="#16A34A", size=9.8, weight="bold")

arrow(ax, 67.5, 31, 71.5, 27, color="#D97706")
box(ax, 72, 22, 26, 9.5, "R4, R5 -> черга ->\n200 після паузи", fc=AMBER, ec="#D97706", size=9.5, weight="bold")

arrow(ax, 67.5, 24, 71.5, 14, color="#DC2626")
box(ax, 72, 9, 26, 9, "R6 -> 429 (черга повна)", fc=RED, ec="#DC2626", size=9.5, weight="bold")

save(fig, __file__)
