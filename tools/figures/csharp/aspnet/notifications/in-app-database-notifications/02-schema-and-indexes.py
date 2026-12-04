"""Схема 2: Таблиця Notifications та покриття запитів двома складеними індексами."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, arrow, box, canvas, save

fig, ax = canvas(11.5, 6.0)

ax.text(24, 95, "Таблиця Notifications (SQLite)", ha="center", va="center",
        fontsize=12.5, fontweight="bold", color=INK)

columns = [
    ("Id", "INTEGER PK AUTOINCREMENT", AMBER),
    ("UserId", "INTEGER NOT NULL", BLUE),
    ("Type", "TEXT NOT NULL ('like', 'comment'...)", GREY),
    ("Message", "TEXT NOT NULL", GREY),
    ("ActionUrl", "TEXT NULL (може бути null)", GREY),
    ("IsRead", "INTEGER NOT NULL (0 або 1)", GREEN),
    ("CreatedAt", "TEXT NOT NULL (UTC ISO-8601)", BLUE),
]

y = 80
for col, desc, fc in columns:
    box(ax, 2.5, y, 13, 9.2, col, fc=fc, mono=True, size=9.8, weight="bold")
    box(ax, 16.5, y, 29.5, 9.2, desc, fc="#F8FAFC", size=9.2, align="left")
    y -= 11.4

ax.text(74.5, 95, "Два складені індекси (правило лівого префікса)", ha="center", va="center",
        fontsize=11.8, fontweight="bold", color=INK)

box(ax, 51, 63, 47, 25,
    "IX_Notifications_UserId_CreatedAt\n"
    "(UserId ASC, CreatedAt DESC)\n"
    "Покриває:\n"
    "- усі нотифікації userId з пагінацією\n"
    "- будь-який фільтр лише за UserId",
    fc=BLUE, ec=ACCENT, size=9.2, align="left")

box(ax, 51, 31, 47, 27,
    "IX_Notifications_UserId_IsRead_CreatedAt\n"
    "(UserId ASC, IsRead ASC, CreatedAt DESC)\n"
    "Покриває:\n"
    "- підрахунок непрочитаних (UserId + !IsRead)\n"
    "- стрічку непрочитаних із пагінацією\n"
    "  (UserId + !IsRead + ORDER BY CreatedAt DESC)",
    fc=GREEN, ec="#16A34A", size=9.2, align="left")

box(ax, 51, 8, 47, 18,
    "Окремі індекси (UserId) та (UserId, IsRead) зайві:\n"
    "вони вже є лівими префіксами складених індексів,\n"
    "але сповільнювали б кожен INSERT і UPDATE.",
    fc=AMBER, ec="#D97706", size=9.0, align="left")

arrow(ax, 46.5, 73, 50.5, 75.5, color=ACCENT, lw=1.4)
arrow(ax, 46.5, 27, 50.5, 44.5, color="#16A34A", lw=1.4)

save(fig, __file__)
