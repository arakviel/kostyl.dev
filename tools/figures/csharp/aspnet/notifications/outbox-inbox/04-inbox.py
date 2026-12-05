from _head import *

fig, ax = canvas(12, 4.8)
for y, title, middle, end, color in [(66, "Перша доставка", "INSERT inbox:\n1 рядок", "робота + COMMIT\nack", GREEN),
                                     (20, "Повторна доставка", "INSERT inbox:\n0 рядків", "пропустити\nack", AMBER)]:
    ax.text(2, y + 23, title, fontsize=14, fontweight="bold", color=INK)
    box(ax, 2, y, 24, 18, "повідомлення\nMessageId = 7", GREY)
    box(ax, 38, y, 24, 18, middle, BLUE)
    box(ax, 74, y, 24, 18, end, color)
    arrow(ax, 27, y + 9, 37, y + 9)
    arrow(ax, 63, y + 9, 73, y + 9)
save(fig, __file__)
