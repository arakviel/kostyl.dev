from _head import *

fig, ax = canvas(12, 4.6)
for i, (title, db, color) in enumerate([("Оплата", "база платежів", GREEN),
                                        ("Доступ", "база курсів", RED),
                                        ("Квитанція", "поштовий сервіс", GREY)]):
    x = 4 + i * 33
    box(ax, x, 56, 26, 22, title, color)
    box(ax, x, 18, 26, 20, db, GREY)
    arrow(ax, x + 13, 55, x + 13, 39)
    if i < 2:
        arrow(ax, x + 27, 67, x + 32, 67)
ax.text(17, 6, "COMMIT уже зроблено", ha="center", fontsize=12, color=INK)
ax.text(50, 6, "крок не вдався", ha="center", fontsize=12, color=INK)
ax.text(83, 6, "ще не виконувалась", ha="center", fontsize=12, color=INK)
ax.text(50, 90, "ROLLBACK, спільного для всіх трьох, не існує", ha="center", fontsize=14, fontweight="bold", color=INK)
save(fig, __file__)
