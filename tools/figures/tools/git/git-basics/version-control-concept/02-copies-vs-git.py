"""Порівняння ручних копій папок із єдиним Git-репозиторієм."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import AMBER, BLUE, GREEN, INK, RED, arrow, box, canvas, save

fig, ax = canvas(12, 4.3)
ax.text(50, 94, "Ручні копії папок проти історії комітів у Git", ha="center", fontsize=14, fontweight="bold", color=INK)

# Ліва сторона — копії папок
box(ax, 2, 10, 42, 74, "", fc="#F8FAFC", ec="#CBD5E1", lw=1.4)
ax.text(23, 79, "Копії папок (немає контролю версій)", ha="center", fontsize=11.5, fontweight="bold", color=INK)
folders = [("dev-notes/", 61), ("dev-notes-new/", 45), ("dev-notes-final/", 29), ("dev-notes-final-2/", 13)]
for name, y in folders:
    box(ax, 8, y, 30, 11, name, fc=RED if "final" in name else AMBER, mono=True, size=10.5)
ax.text(23, 4, "Невідомо: що змінилося, коли й навіщо.", ha="center", fontsize=9.8, color="#475569")

# Права сторона — Git repo
box(ax, 48, 10, 50, 74, "", fc="#F8FAFC", ec="#CBD5E1", lw=1.4)
ax.text(73, 79, "Одна папка dev-notes/ + прихована .git/", ha="center", fontsize=11.5, fontweight="bold", color=INK)
commits = [
    ("664aa27\nInitial\nsite", 56.5, BLUE),
    ("4d2ab9e\nRename\nnav", 73.0, GREEN),
    ("88e3939\nDarken\naccent", 89.5, GREEN),
]
for idx, (label, cx, fc) in enumerate(commits):
    box(ax, cx - 6.0, 40, 12.0, 26, label, fc=fc, mono=True, size=8.3)
    if idx > 0:
        arrow(ax, cx - 10.1, 53, cx - 6.4, 53, lw=1.4)
ax.text(73, 24, "Одна робоча папка · автор · дата · опис\nПостроковий git diff між будь-якими комітами",
        ha="center", va="center", fontsize=10, color=INK)
ax.text(73, 4, "Економне зберігання й безпечна навігація історією.", ha="center", fontsize=9.8, color="#475569")

save(fig, __file__)
