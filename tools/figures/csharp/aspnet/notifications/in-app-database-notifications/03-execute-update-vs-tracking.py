"""Схема 3: Завантаження в пам'ять + N UPDATE vs ExecuteUpdateAsync (1 SQL UPDATE)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import AMBER, BLUE, GREEN, GREY, RED, arrow, box, canvas, save

fig, ax = canvas(11.5, 5.4)

# Верхня гілка: класичний SaveChangesAsync для 1000 записів
ax.text(2.5, 93, "Класичний підхід (ToListAsync + цикл + SaveChangesAsync) для 1000 записів",
        fontsize=11.5, fontweight="bold", color="#991B1B")

box(ax, 2.5, 62, 22, 22, "ASP.NET API\nChange Tracker\n(1000 об'єктів у RAM)", fc=RED, ec="#DC2626", size=9.5, weight="bold")
arrow(ax, 25.2, 77, 45.5, 77, label="1. SELECT ... (1000 рядків)", size=9.0, color="#DC2626")
arrow(ax, 25.2, 66, 45.5, 66, label="2. 1000x UPDATE у БД", size=9.0, color="#DC2626")
box(ax, 46.2, 62, 18.5, 22, "SQLite\nNotifications", fc=GREY, size=10.2, weight="bold")
box(ax, 67.5, 62, 30, 22, "1001 SQL-запит\nВисоке споживання RAM\nі 1001 мережевий round-trip", fc=AMBER, ec="#D97706", size=9.3, weight="bold")

# Розділювач
ax.plot([2, 98], [52, 52], color="#CBD5E1", lw=1.2, ls="--")

# Нижня гілка: ExecuteUpdateAsync
ax.text(2.5, 43, "Пряме оновлення на боці БД (ExecuteUpdateAsync)",
        fontsize=11.5, fontweight="bold", color="#166534")

box(ax, 2.5, 11, 22, 24, "ASP.NET API\n0 об'єктів у RAM\nTracker порожній", fc=GREEN, ec="#16A34A", size=9.5, weight="bold")
arrow(ax, 25.2, 23, 45.5, 23, label="1x UPDATE ... WHERE", size=9.2, color="#16A34A")
box(ax, 46.2, 11, 18.5, 24, "SQLite\nNotifications\n(оновлення в БД)", fc=GREEN, ec="#16A34A", size=9.8, weight="bold")
box(ax, 67.5, 11, 30, 24, "1 SQL-запит незалежно\nвід кількості рядків\nПовертає число updated", fc=BLUE, ec="#2563EB", size=9.3, weight="bold")

save(fig, __file__)
