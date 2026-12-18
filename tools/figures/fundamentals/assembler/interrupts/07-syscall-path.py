import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save

fig, ax = canvas(12.5, 5)
ax.text(12, 95, "Linux", ha="center", fontsize=15, fontweight="bold")
ax.text(62, 95, "Windows", ha="center", fontsize=15, fontweight="bold")
ax.plot([30, 30], [2, 99], color="#CBD5E1", lw=1.2)
ax.plot([0, 100], [30, 30], color=INK, lw=1.6, ls="--")
ax.text(70, 33.5, "режим користувача", ha="right", fontsize=11.5, color=ACCENT)
ax.text(70, 24, "режим ядра", ha="right", fontsize=11.5, color="#DC2626")

box(ax, 2, 61, 24, 20, "ваш код\nmov eax, 1\nsyscall", fc=BLUE, size=12, mono=True)
box(ax, 4, 6, 20, 13, "ядро Linux", fc=RED, size=13)
arrow(ax, 14, 60, 14, 20.5)

box(ax, 34, 62, 18, 17, "ваш код\ncall WriteFile", fc=BLUE, size=12)
box(ax, 57, 62, 18, 17, "kernel32.dll\nkernelbase.dll", fc=GREY, size=12)
box(ax, 80, 62, 18, 17, "ntdll.dll\nsyscall", fc=AMBER, size=12)
box(ax, 79, 6, 20, 13, "ядро Windows", fc=RED, size=13)
arrow(ax, 53, 70.5, 56, 70.5)
arrow(ax, 76, 70.5, 79, 70.5)
arrow(ax, 89, 61, 89, 20.5)

ax.text(15.5, 47, "номери викликів\nсталі: програма\nможе робити\nsyscall сама", fontsize=11, va="center")
ax.text(60, 47, "номери системних викликів змінюються між версіями Windows,\nтому програма викликає функції з документованими іменами",
        ha="center", va="center", fontsize=11.5)
save(fig, __file__)
