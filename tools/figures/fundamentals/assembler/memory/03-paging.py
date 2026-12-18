import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, arrow, box, canvas, save

fig, ax = canvas(12, 5.6)
ax.text(12, 97, "Процес A: віртуальні", ha="center", fontsize=14, fontweight="bold")
ax.text(50, 97, "Фізична RAM", ha="center", fontsize=14, fontweight="bold")
ax.text(88, 97, "Процес B: віртуальні", ha="center", fontsize=14, fontweight="bold")

a = [(74, "0x00401000  код", BLUE), (56, "0x00642000  дані", GREEN), (38, "0x2000_0000  купа", GREEN)]
b = [(74, "0x00401000  код", BLUE), (56, "0x00642000  дані", AMBER), (38, "0x2000_0000  купа", AMBER)]
for y, text, color in a:
    box(ax, 1, y, 23, 12, text, fc=color, mono=True, size=11.5)
for y, text, color in b:
    box(ax, 76, y, 23, 12, text, fc=color, mono=True, size=11.5)

frames = [(78, "кадр 17: код", BLUE), (63, "кадр 3: дані B", AMBER), (48, "кадр 52: дані A", GREEN),
          (33, "кадр 8: купа A", GREEN), (18, "кадр 91: купа B", AMBER)]
for y, text, color in frames:
    box(ax, 38, y, 24, 10, text, fc=color, size=12)

arrow(ax, 25, 80, 37, 83)
arrow(ax, 25, 62, 37, 53)
arrow(ax, 25, 44, 37, 38)
arrow(ax, 75, 80, 63, 83)
arrow(ax, 75, 62, 63, 68)
arrow(ax, 75, 44, 63, 23)
ax.text(50, 7, "Сторінка і кадр займають 4 КіБ. Однакова віртуальна адреса у двох процесів\n"
        "веде в різні кадри, а спільний код може лежати в RAM один раз.", ha="center", va="center", fontsize=12.5)
save(fig, __file__)
