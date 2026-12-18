import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, box, canvas, save  # noqa: E402

fig, ax = canvas(11, 6)

ax.text(24, 97, "Адресний простір пам'яті", ha="center", fontsize=14, fontweight="bold")
ax.text(24, 91.5, "інструкції mov, add, cmp …", ha="center", fontsize=12, family="DejaVu Sans Mono")
memory = [
    ("0x00000000   RAM", GREY, 76),
    ("0x000A0000   відеопам'ять VGA", AMBER, 63),
    ("    0x000B8000  текстовий буфер", AMBER, 50),
    ("0x000C0000   ROM, BIOS", GREY, 37),
    ("0x00100000   RAM", GREY, 24),
    ("…  регістри інших пристроїв", GREEN, 11),
]
for text, color, y in memory:
    box(ax, 3, y, 42, 11, text, fc=color, mono=True, size=11.5, align="left")

ax.text(76, 97, "Простір портів: 0x0000–0xFFFF", ha="center", fontsize=14, fontweight="bold")
ax.text(76, 91.5, "лише інструкції in та out", ha="center", fontsize=12, family="DejaVu Sans Mono")
ports = [
    ("0x20, 0x21     контролер переривань", GREY, 76),
    ("0x40–0x43      таймер", GREY, 63),
    ("0x60, 0x64     клавіатура", BLUE, 50),
    ("0x70, 0x71     годинник (CMOS)", BLUE, 37),
    ("0x3D4, 0x3D5   керування VGA", AMBER, 24),
    ("0x3F8–0x3FF    послідовний порт COM1", BLUE, 11),
]
for text, color, y in ports:
    box(ax, 53, y, 46, 11, text, fc=color, mono=True, size=11.5, align="left")

ax.text(50, 1, "Одна й та сама цифра 0x60 у двох просторах означає різні речі",
        ha="center", fontsize=12.5)
save(fig, __file__)
