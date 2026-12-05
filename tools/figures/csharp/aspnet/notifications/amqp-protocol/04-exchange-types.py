from _head import *

fig, ax = canvas(12, 6)
rows = [
    (70, "direct", "key = email", [("прив'язка email", True), ("прив'язка sms", False)]),
    (38, "fanout", "key ігнорується", [("прив'язка без ключа", True), ("прив'язка без ключа", True)]),
    (6, "topic", "key = order.failed", [("шаблон order.*", True), ("шаблон *.paid", False)]),
]
for y, name, key, targets in rows:
    box(ax, 2, y + 6, 22, 14, key, BLUE, size=12.5, mono=False)
    box(ax, 36, y + 6, 18, 14, name, AMBER, weight="bold")
    arrow(ax, 25, y + 13, 35, y + 13)
    for i, (text, hit) in enumerate(targets):
        ty = y + 14 - i * 14
        box(ax, 70, ty, 28, 10, text, GREEN if hit else GREY, size=12)
        arrow(ax, 55, y + 13, 69, ty + 5, color=INK if hit else "#94A3B8", ls="-" if hit else ":")
ax.text(50, 98, "Зелена черга отримує копію повідомлення", ha="center", fontsize=13)
save(fig, __file__)
