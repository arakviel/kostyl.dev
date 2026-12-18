import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save

fig, ax = canvas(12, 5.6)
box(ax, 25, 88, 50, 9, "Подія, що перериває виконання", fc=GREY, size=15, weight="bold")

columns = [
    (1, BLUE, "Апаратне переривання", "надходить іззовні,\nу будь-який момент",
     ["масковане (IRQ): таймер,\nклавіатура, диск, мережа", "немасковане (NMI):\nаварія обладнання"]),
    (34.5, AMBER, "Виняток процесора", "виникає через інструкцію,\nяка виконується",
     ["fault: ділення на 0,\nнемає сторінки", "trap: int3\nabort: подвійний збій"]),
    (68, GREEN, "Програмне переривання", "програма викликає\nйого навмисно",
     ["int n: сервіси BIOS,\nDOS, int 0x80", "syscall: окремий\nшлях у ядро"]),
]
for x, color, title, subtitle, items in columns:
    arrow(ax, 50, 86, x + 15.5, 76)
    box(ax, x, 63, 31, 12, title, fc=color, size=14, weight="bold")
    ax.text(x + 15.5, 54, subtitle, ha="center", va="center", fontsize=12.5)
    for i, item in enumerate(items):
        box(ax, x + 1.5, 28 - i * 21, 28, 17, item, fc="white", size=12.5)

ax.text(16.5, -4, "асинхронне", ha="center", fontsize=13, color=ACCENT, fontweight="bold")
ax.text(66.5, -4, "синхронні: з тими самими даними\nвиникають у тому самому місці",
        ha="center", fontsize=12.5, color=ACCENT, fontweight="bold")
save(fig, __file__)
