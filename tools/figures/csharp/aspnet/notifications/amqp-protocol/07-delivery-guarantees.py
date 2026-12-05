from _head import *

fig, ax = canvas(12, 5)
rows = [
    (68, "at-most-once", "ack одразу при доставці", "збій: повідомлення втрачено", RED),
    (40, "at-least-once", "ack після обробки", "збій: повтор, можливий дубль", AMBER),
    (12, "exactly-once", "broker сам не гарантує", "at-least-once + захист від дублів", GREEN),
]
for y, name, how, result, color in rows:
    box(ax, 1, y, 24, 18, name, BLUE, weight="bold")
    box(ax, 33, y, 28, 18, how, GREY, size=12)
    box(ax, 69, y, 30, 18, result, color, size=11.5)
    arrow(ax, 26, y + 9, 32, y + 9)
    arrow(ax, 62, y + 9, 68, y + 9)
save(fig, __file__)
