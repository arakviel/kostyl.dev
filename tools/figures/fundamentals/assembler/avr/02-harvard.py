"""Фон Нейман і Гарвард."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import *  # noqa: F403

fig, ax = canvas(12, 4.8)
ax.text(23, 95, "Модель фон Неймана (x86-64)", ha="center", fontsize=15, weight="bold")
box(ax, 2, 40, 16, 22, "процесор", fc=BLUE)
box(ax, 30, 22, 16, 58, "", fc="#F8FAFC")
ax.text(38, 74, "пам'ять", ha="center", fontsize=13)
box(ax, 32, 48, 12, 18, "код", fc=AMBER)
box(ax, 32, 26, 12, 18, "дані", fc=GREEN)
ax.add_patch(FancyArrowPatch((19, 51), (29, 51), arrowstyle="<|-|>", mutation_scale=18, lw=2.2, color=INK))
ax.text(24, 57, "одна\nшина", ha="center", va="bottom", fontsize=12)
ax.text(24, 8, "інструкції й дані йдуть одним шляхом,\nодна адреса — одна комірка", ha="center", fontsize=12)
ax.plot([50, 50], [3, 98], color="#94A3B8", lw=1.2, ls=(0, (4, 4)))

ax.text(76, 95, "Гарвардська архітектура (AVR)", ha="center", fontsize=15, weight="bold")
box(ax, 68, 36, 15, 30, "ядро\nAVR", fc=BLUE)
box(ax, 53, 36, 9, 30, "Flash\n\nкод", fc=AMBER)
box(ax, 89, 36, 9, 30, "SRAM\n\nдані", fc=GREEN)
ax.add_patch(FancyArrowPatch((62.6, 51), (67.6, 51), arrowstyle="-|>", mutation_scale=16, lw=2.2, color=INK))
ax.add_patch(FancyArrowPatch((83.6, 51), (88.4, 51), arrowstyle="<|-|>", mutation_scale=16, lw=2.2, color=INK))
ax.text(65, 72, "16 бітів", ha="center", fontsize=12)
ax.text(86, 72, "8 бітів", ha="center", fontsize=12)
ax.text(76, 8, "дві окремі шини й два адресні простори:\nадреса 0x0100 у Flash і в SRAM — різні комірки", ha="center",
        fontsize=12)
save(fig, __file__)
