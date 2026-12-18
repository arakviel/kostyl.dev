"""Етапи проєкту від вимог до захисту."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(13, 3.9)

stages = [
    ("Вимоги", "що програма\nмає робити", BLUE),
    ("Модулі та\nінтерфейси", "rlebox.h,\nкарта регістрів", BLUE),
    ("Код", "masm/, nasm/,\nmain.cpp", GREEN),
    ("Тести", "граничні значення,\nеталон C++", GREEN),
    ("Налагод-\nження", "дебагер,\nсторожові байти", AMBER),
    ("Докумен-\nтація", "коментарі,\nREADME", GREY),
    ("Захист", "пояснити\nбудь-яку функцію", GREY),
]
w, gap = 11.6, 2.6
x = 0.8
centers = []
for i, (title, artefact, color) in enumerate(stages):
    box(ax, x, 40, w, 26, title, fc=color, size=12.5, weight="bold")
    ax.text(x + w / 2, 33, artefact, ha="center", va="top", fontsize=10.5, linespacing=1.4)
    if i:
        arrow(ax, x - gap + 0.5, 53, x - 0.5, 53)
    centers.append(x + w / 2)
    x += w + gap
ax.annotate("", xy=(centers[2], 70), xytext=(centers[4], 70),
            arrowprops=dict(arrowstyle="-|>", color=ACCENT, lw=1.8, connectionstyle="arc3,rad=0.3"))
ax.text((centers[2] + centers[4]) / 2, 99, "помилка в тесті або в дебагері\nповертає до коду", ha="center", va="center",
        fontsize=11.5, color=ACCENT, linespacing=1.3)
save(fig, __file__)
