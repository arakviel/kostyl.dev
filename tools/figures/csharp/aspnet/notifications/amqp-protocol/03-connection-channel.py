from _head import *

fig, ax = canvas(11, 4)
box(ax, 2, 10, 30, 78, "", BLUE)
ax.text(17, 80, "Застосунок", ha="center", fontweight="bold")
for i, t in enumerate(["channel: publish", "channel: consumer 1", "channel: consumer 2"]):
    y = 56 - i * 19
    box(ax, 5, y, 24, 13, t, "white", size=12)
    arrow(ax, 30, y + 6, 71, y + 6, color="#475569")
box(ax, 40, 10, 22, 78, "", "none", ls="--")
ax.text(51, 82, "одне TCP-з'єднання\n(connection)", ha="center", fontsize=12, bbox=dict(fc="white", ec="none"))
box(ax, 72, 10, 26, 78, "RabbitMQ\n:5672", AMBER)
save(fig, __file__)
