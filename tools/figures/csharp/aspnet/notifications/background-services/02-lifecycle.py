from _head import *

fig, ax = canvas(12, 5)
ax.text(2, 93, "Старт: у порядку реєстрації", fontsize=14, fontweight="bold", color=INK)
for i, name in enumerate(["First.StartAsync", "Second.StartAsync", "вебсервер слухає"]):
    box(ax, 3 + i * 33, 66, 27, 15, name, GREEN if i < 2 else BLUE)
    if i < 2:
        arrow(ax, 31 + i * 33, 73.5, 35 + i * 33, 73.5)
ax.text(2, 47, "Зупинка: у зворотному порядку", fontsize=14, fontweight="bold", color=INK)
for i, name in enumerate(["вебсервер зупинено", "Second.StopAsync", "First.StopAsync"]):
    box(ax, 3 + i * 33, 20, 27, 15, name, BLUE if i == 0 else AMBER)
    if i < 2:
        arrow(ax, 31 + i * 33, 27.5, 35 + i * 33, 27.5)
ax.text(50, 7, "на всю зупинку відведено ShutdownTimeout (типово 30 с)", fontsize=12, color=INK, ha="center")
save(fig, __file__)
