from _head import *

fig, ax = canvas(12, 4.8)
ax.text(2, 94, "Успішна обробка", fontsize=14, fontweight="bold")
steps = [("Ready\nу черзі", GREY), ("Unacked\nу worker", AMBER), ("ack", BLUE), ("видалено", GREEN)]
for i, (t, c) in enumerate(steps):
    box(ax, 2 + i * 26, 64, 18, 20, t, c)
    if i < 3:
        arrow(ax, 21 + i * 26, 74, 27 + i * 26, 74)
ax.text(2, 46, "Worker упав до ack", fontsize=14, fontweight="bold")
steps = [("Ready\nу черзі", GREY), ("Unacked\nу worker", AMBER), ("канал\nзакрито", RED), ("Ready\nredelivered", GREY)]
for i, (t, c) in enumerate(steps):
    box(ax, 2 + i * 26, 14, 18, 20, t, c)
    if i < 3:
        arrow(ax, 21 + i * 26, 24, 27 + i * 26, 24)
save(fig, __file__)
