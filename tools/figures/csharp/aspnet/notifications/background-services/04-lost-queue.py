from _head import *

fig, ax = canvas(12, 4.4)
ax.text(50, 92, "Черга Channel<T> лежить у пам'яті процесу: Ctrl+C під час обробки 30 задач", fontsize=14, fontweight="bold", color=INK, ha="center")
for x, w, title, color in [(3, 25, "5 виконано", GREEN), (31, 18, "1 перервано", AMBER), (52, 45, "24 чекали в черзі", RED)]:
    box(ax, x, 40, w, 24, title, color)
ax.text(15.5, 28, "записані в базу", ha="center", fontsize=12, color=INK)
ax.text(40, 28, "скасована", ha="center", fontsize=12, color=INK)
ax.text(74.5, 28, "зникли разом із процесом", ha="center", fontsize=12, color=INK)
ax.text(50, 10, "клієнт уже отримав 202 Accepted на всі 30", ha="center", fontsize=13, color=INK)
save(fig, __file__)
