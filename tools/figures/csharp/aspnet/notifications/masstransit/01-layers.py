from _head import *

fig, ax = canvas(12, 4.6)
box(ax, 4, 74, 92, 18, "Ваш код: контракти, IConsumer<T>, Publish / Send", GREEN)
box(ax, 4, 38, 92, 26, "MassTransit: топологія, серіалізація, DI, retry, outbox, saga", BLUE)
for i, name in enumerate(["RabbitMQ", "Azure Service Bus", "Amazon SQS", "SQL transport"]):
    box(ax, 4 + i * 23.5, 8, 21.5, 18, name, AMBER if i == 0 else GREY)
arrow(ax, 50, 73, 50, 65)
arrow(ax, 50, 37, 50, 28)
save(fig, __file__)
