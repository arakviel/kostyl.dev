"""Схема 6: Архітектура з OpenFGA (production-ready ReBAC на базі Google Zanzibar)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save

fig, ax = canvas(11, 4.4)

ax.text(50, 92, "Production ReBAC: винесення графа відносин в OpenFGA",
        ha="center", fontsize=13, fontweight="bold", color=INK)

box(ax, 1, 34, 17, 34, "Клієнт\nGET /docs/1\n(JWT / Cookie)", fc=GREY, size=10, weight="bold")
arrow(ax, 18.5, 51, 22.5, 51)

box(ax, 23, 34, 23, 34, "ASP.NET Core API\n1. Перевіряє JWT\n2. Викликає OpenFGA\n3. Читає документ",
    fc=BLUE, ec=ACCENT, size=9.8, weight="bold")

arrow(ax, 46.5, 60, 66.5, 68, color=ACCENT)
ax.text(56.5, 70, "Check(dave, viewer, doc:1)", ha="center", va="bottom", fontsize=9.2, color=ACCENT, fontweight="bold")

arrow(ax, 66.5, 56, 46.5, 48, color="#16A34A")
ax.text(56.5, 47, "allowed: true", ha="center", va="top", fontsize=9.2, color="#16A34A", fontweight="bold")

box(ax, 67, 48, 32, 32, "OpenFGA (Docker / сервіс)\nМодель + кешований граф\nкортежів (Zanzibar)",
    fc=GREEN, ec="#16A34A", size=10, weight="bold")

arrow(ax, 46.5, 38, 66.5, 22, color="#64748B")
ax.text(55, 22, "SELECT Document", ha="center", va="top", fontsize=9.2, color="#475569", fontweight="bold")

box(ax, 67, 8, 32, 24, "Основна БД (SQLite / Postgres)\nДокументи, користувачі,\nбізнес-дані",
    fc=AMBER, ec="#D97706", size=10)

save(fig, __file__)
