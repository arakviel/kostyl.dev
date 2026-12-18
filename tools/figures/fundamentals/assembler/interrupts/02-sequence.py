import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save

fig, ax = canvas(12, 5.8)
ax.text(16, 98, "Перервана програма", ha="center", fontsize=14, fontweight="bold")
ax.text(50, 98, "Процесор", ha="center", fontsize=14, fontweight="bold")
ax.text(84, 98, "Обробник", ha="center", fontsize=14, fontweight="bold")

box(ax, 3, 83, 26, 9, "інструкція N-1", fc=BLUE, size=12.5)
box(ax, 3, 72, 24, 9, "інструкція N", fc=BLUE, size=12.5)
box(ax, 3, 1, 26, 9, "інструкція N+1", fc=BLUE, size=12.5)

steps = ["1. завершити інструкцію N", "2. дізнатися номер вектора", "3. покласти в стек\nприпорці та адресу повернення",
         "4. заборонити переривання", "5. узяти з таблиці адресу\nобробника й перейти"]
ys = [73, 61, 45, 33, 17]
heights = [9, 9, 12, 9, 12]
for text, y, h in zip(steps, ys, heights):
    box(ax, 32, y, 36, h, text.replace("припорці", "прапорці"), fc=GREY, size=12.5)
for i in range(len(ys) - 1):
    arrow(ax, 50, ys[i] - 0.8, 50, ys[i + 1] + heights[i + 1] + 0.8)
arrow(ax, 27.5, 76.5, 31.5, 76.5)
ax.plot([68.5, 69.5, 69.5], [23, 23, 83.5], color=INK, lw=1.6)
arrow(ax, 69.3, 83.5, 71, 83.5)

box(ax, 71, 78, 27, 11, "зберегти регістри,\nякі буде змінено", fc=GREEN, size=12.5)
box(ax, 71, 63, 27, 9, "виконати роботу", fc=GREEN, size=12.5)
box(ax, 71, 46, 27, 11, "відновити регістри", fc=GREEN, size=12.5)
box(ax, 71, 29, 27, 11, "iret / reti: повернути\nадресу та прапорці", fc=AMBER, size=12.5)
arrow(ax, 84.5, 77, 84.5, 73)
arrow(ax, 84.5, 62, 84.5, 58)
arrow(ax, 84.5, 45, 84.5, 41)
ax.plot([84.5, 84.5], [28, 5.5], color=INK, lw=1.6)
arrow(ax, 84.8, 5.5, 29.8, 5.5)
save(fig, __file__)
