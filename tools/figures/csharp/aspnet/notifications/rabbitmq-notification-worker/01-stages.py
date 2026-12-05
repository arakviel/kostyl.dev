from _head import *

fig, ax = canvas(12, 6.2)
def title(y, t):
    ax.text(1, y, t, fontsize=13.5, fontweight="bold")
title(96, "Етап 1. Consumer усередині API")
box(ax, 2, 72, 40, 18, "Процес API\nendpoint + BackgroundService", BLUE, size=12)
box(ax, 66, 72, 24, 18, "RabbitMQ", AMBER)
arrow(ax, 43, 85, 65, 85)
arrow(ax, 65, 77, 43, 77)
title(63, "Етап 2. Окремий Worker Service на тій самій машині")
box(ax, 2, 39, 18, 18, "API", BLUE)
box(ax, 38, 39, 22, 18, "RabbitMQ", AMBER)
box(ax, 78, 39, 20, 18, "Worker", GREEN)
arrow(ax, 21, 48, 37, 48)
arrow(ax, 61, 48, 77, 48)
title(29, "Етап 3. Кілька worker на інших серверах")
box(ax, 2, 4, 18, 18, "Сервер A\nAPI", BLUE, size=12)
box(ax, 38, 4, 22, 18, "Сервер B\nRabbitMQ", AMBER, size=12)
for i, name in enumerate(["Сервер C: Worker", "Сервер D: Worker"]):
    box(ax, 74, 14 - i * 13, 24, 9, name, GREEN, size=11.5)
    arrow(ax, 61, 13, 73, 18.5 - i * 13)
arrow(ax, 21, 13, 37, 13)
save(fig, __file__)
