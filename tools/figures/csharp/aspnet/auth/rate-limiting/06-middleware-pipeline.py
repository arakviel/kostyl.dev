"""Схема 6: Порядок middleware у pipeline ASP.NET Core (правильний vs помилковий)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save

fig, ax = canvas(11, 4.8)

# Правильний порядок
ax.text(2, 91, "Правильно: UseRateLimiter() після UseAuthentication()",
        fontsize=12.5, fontweight="bold", color="#16A34A")

box(ax, 2, 63, 14, 20, "HTTP-запит\n+ X-Api-Key", fc=GREY, size=10.5)
arrow(ax, 16.5, 73, 21.5, 73)
box(ax, 22, 63, 21, 20, "UseAuthentication()\nзаповнює\nHttpContext.User", fc=BLUE, ec=ACCENT, size=10.5, weight="bold")
arrow(ax, 43.5, 73, 48.5, 73)
box(ax, 49, 63, 19, 20, "UseAuthorization()\nперевіряє права", fc=BLUE, ec=ACCENT, size=10.5)
arrow(ax, 68.5, 73, 73.5, 73)
box(ax, 74, 63, 24, 20, "UseRateLimiter()\nбачить UserId і plan\n-> правильна партиція", fc=GREEN, ec="#16A34A", size=10.5, weight="bold")

# Розділювач
ax.plot([2, 98], [52, 52], color="#CBD5E1", lw=1.2, ls="--")

# Помилковий порядок
ax.text(2, 43, "Помилка: UseRateLimiter() до UseAuthentication()",
        fontsize=12.5, fontweight="bold", color="#DC2626")

box(ax, 2, 14, 14, 20, "HTTP-запит\n+ X-Api-Key", fc=GREY, size=10.5)
arrow(ax, 16.5, 24, 21.5, 24)
box(ax, 22, 14, 27, 20, "UseRateLimiter()\nUser.Identity == null!\nусі клієнти -> анонімні", fc=RED, ec="#DC2626", size=10.5, weight="bold")
arrow(ax, 49.5, 24, 54.5, 24)
box(ax, 55, 14, 21, 20, "UseAuthentication()\nзапізно: ліміт уже\nспрацював за IP", fc=AMBER, ec="#D97706", size=10.5)
arrow(ax, 76.5, 24, 81.5, 24)
box(ax, 82, 14, 16, 20, "Endpoint\n(або 429)", fc=GREY, size=10.5)

save(fig, __file__)
