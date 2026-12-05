from _head import *

fig, ax = canvas(12, 3.8)
ax.text(50, 92, "Одне повідомлення в TCP-потоці: кілька frame з номером channel", ha="center", fontsize=13)
x = 1
for text, color, w in [("method\nbasic.publish\nexchange, key", BLUE, 28),
                       ("header\nрозмір тіла,\nproperties", AMBER, 28),
                       ("body\nбайти\n(частина 1)", GREEN, 17.5),
                       ("body\nбайти\n(частина 2)", GREEN, 17.5)]:
    box(ax, x, 30, w, 42, text, color, size=12)
    x += w + 2
ax.text(50, 12, "кожен frame: тип | channel | розмір | payload | кінець", ha="center", fontsize=12.5, fontfamily="DejaVu Sans Mono")
save(fig, __file__)
