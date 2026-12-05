from _head import *

fig, ax = canvas(12, 5)
ax.text(50, 93, "Таблиця outbox, FOR UPDATE SKIP LOCKED", ha="center", fontsize=14, fontweight="bold", color=INK)
rows = [("рядки 1–20: заблоковані", BLUE), ("рядки 21–40: заблоковані", GREEN), ("рядки 41–60: вільні", GREY)]
for i, (text, color) in enumerate(rows):
    box(ax, 33, 60 - i * 24, 34, 18, text, color)
box(ax, 3, 60, 16, 18, "relay A", BLUE)
box(ax, 81, 36, 16, 18, "relay B", GREEN)
arrow(ax, 20, 69, 32, 69)
arrow(ax, 80, 45, 68, 45)
ax.text(84, 66, "рядки 1–20\nпропускає", ha="center", fontsize=12, color=INK)
save(fig, __file__)
