from _head import *

fig, ax = canvas(12, 4.4)
box(ax, 2, 40, 16, 20, "Publish\n(SendEmail)", BLUE)
box(ax, 25, 40, 22, 20, "exchange\nContracts:SendEmail", GREY)
box(ax, 54, 40, 17, 20, "exchange\nsend-email", GREY)
box(ax, 78, 40, 20, 20, "queue\nsend-email", AMBER)
for a, b in [(19, 24), (48, 53), (72, 77)]:
    arrow(ax, a, 50, b, 50)
ax.text(36, 74, "за типом повідомлення", ha="center", fontsize=12, color=INK)
ax.text(75, 74, "за іменем consumer", ha="center", fontsize=12, color=INK)
ax.text(50, 18, "новий підписник додає свою пару exchange + queue і binding від exchange типу", ha="center", fontsize=12, color=INK)
save(fig, __file__)
