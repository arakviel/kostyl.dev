import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(11, 5.4)

ax.text(12, 97, "програма", ha="center", fontsize=13, fontweight="bold")
box(ax, 2, 72, 20, 14, "DDRx\nнапрямок", fc=AMBER, size=13)
box(ax, 2, 42, 20, 14, "PORTx\nщо видати", fc=BLUE, size=13)
box(ax, 2, 10, 20, 14, "PINx\nщо зараз є", fc=GREEN, size=13)

box(ax, 44, 57, 28, 14, "вихідний підсилювач\nякщо DDR = 1", fc=GREY, size=12)
box(ax, 44, 33, 28, 14, "підтягувальний резистор\nDDR = 0 і PORT = 1", fc=GREY, size=12)

ax.plot([86, 86], [17, 64], color="#1E293B", lw=2)
box(ax, 90, 43, 9, 14, "вивід\nPxn", fc="white", size=12.5)
ax.plot([86, 90], [50, 50], color="#1E293B", lw=2)

# DDR вмикає підсилювач
ax.plot([22.5, 58], [79, 79], color="#D97706", lw=1.8)
arrow(ax, 58, 79, 58, 72, color="#D97706")
ax.text(34, 81.5, "вмикає вихід", ha="center", fontsize=12)

arrow(ax, 22.5, 52, 43.5, 63, color=ACCENT)
ax.text(30, 61.5, "рівень 0 або 1", ha="center", fontsize=12, rotation=0)
arrow(ax, 22.5, 46, 43.5, 40, color=ACCENT)

arrow(ax, 72.5, 64, 86, 64)
arrow(ax, 72.5, 40, 86, 40)
ax.text(79, 42.5, "до 5 В", ha="center", fontsize=12)

arrow(ax, 86, 17, 22.5, 17, color="#16A34A")
ax.text(54, 20, "фактичний рівень на виводі читається завжди", ha="center", fontsize=12)

save(fig, __file__)
