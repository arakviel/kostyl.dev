from _head import *

fig, ax = canvas(12, 4.8)
ax.text(50, 93, "Відповідь push service визначає, що робити з підпискою", fontsize=14, fontweight="bold", color=INK, ha="center")
for y, code, action, color in [(66, "201", "прийнято; доставка ще попереду", GREEN),
                               (44, "404 / 410", "підписки немає: видалити з бази", RED),
                               (22, "429", "забагато запитів: повторити пізніше", AMBER),
                               (0, "413", "завелике тіло: скоротити", GREY)]:
    box(ax, 8, y + 2, 20, 17, code, color)
    box(ax, 38, y + 2, 54, 17, action, GREY)
    arrow(ax, 29, y + 10.5, 37, y + 10.5)
save(fig, __file__)
