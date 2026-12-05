from _head import *

fig, ax = canvas(12, 4.6)
rows = [(68, "relay", [("SELECT\nрядків", GREY), ("publish", BLUE), ("падіння", RED), ("COMMIT\nне відбувся", GREY)]),
        (24, "після рестарту", [("SELECT тих самих\nрядків", GREY), ("publish\nще раз", AMBER), ("COMMIT", GREEN)])]
for y, title, steps in rows:
    ax.text(2, y + 22, title, fontsize=14, fontweight="bold", color=INK)
    for i, (text, color) in enumerate(steps):
        box(ax, 2 + i * 25, y, 19, 18, text, color)
        if i < len(steps) - 1:
            arrow(ax, 22 + i * 25, y + 9, 26 + i * 25, y + 9)
ax.text(50, 8, "broker отримав повідомлення двічі з тим самим MessageId", ha="center", fontsize=13, color=INK)
save(fig, __file__)
