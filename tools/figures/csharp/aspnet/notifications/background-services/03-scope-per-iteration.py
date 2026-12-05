from _head import *

fig, ax = canvas(12, 5)
box(ax, 3, 66, 94, 18, "фоновий сервіс: singleton, живе весь час роботи застосунку", AMBER)
for i in range(3):
    x = 3 + i * 33
    box(ax, x, 30, 27, 18, f"ітерація {i + 1}: scope", BLUE)
    box(ax, x, 6, 27, 16, "власний DbContext", GREEN)
    arrow(ax, x + 13.5, 65, x + 13.5, 49)
    arrow(ax, x + 13.5, 29, x + 13.5, 23)
ax.text(50, 94, "IServiceScopeFactory.CreateAsyncScope() на кожну одиницю роботи", fontsize=14, fontweight="bold", color=INK, ha="center")
save(fig, __file__)
