from _head import *

fig, ax = canvas(12, 5)
ax.text(2, 94, "Хореографія: кожен реагує на чужу подію", fontsize=14, fontweight="bold", color=INK)
for i, name in enumerate(["замовлення", "оплата", "доступ", "пошта"]):
    box(ax, 3 + i * 25.5, 66, 17, 15, name, BLUE)
    if i < 3:
        arrow(ax, 21 + i * 25.5, 73.5, 28 + i * 25.5, 73.5)
ax.text(2, 52, "Оркестрація: порядок знає один учасник", fontsize=14, fontweight="bold", color=INK)
box(ax, 38, 28, 24, 15, "оркестратор", AMBER)
for i, name in enumerate(["оплата", "доступ", "пошта"]):
    x = 10 + i * 31
    box(ax, x, 3, 18, 13, name, BLUE)
    arrow(ax, 44 + i * 6, 27, x + 9, 17)
save(fig, __file__)
