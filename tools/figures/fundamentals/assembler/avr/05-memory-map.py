"""Три види пам'яті ATmega328P та їхні адреси."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import *  # noqa: F403

fig, ax = canvas(12, 7)


def column(x, title, parts, w=22):
    ax.text(x + w / 2, 97, title, ha="center", fontsize=14, weight="bold")
    y = 92
    for height, text, color, top in parts:
        y -= height
        box(ax, x, y, w, height - 1.4, text, fc=color, size=12)
        ax.text(x - 1.2, y + height - 2.6, top, ha="right", va="center", fontsize=11,
                fontfamily="DejaVu Sans Mono")


column(8, "Flash: 32 КіБ", [(13, "вектори переривань", BLUE, "0x0000"),
                             (48, "програма та таблиці\n(.cseg)", AMBER, "0x0034"),
                             (13, "місце для\nзавантажувача", GREY, "кінець")])
ax.text(19, 7, "адреси в словах по 2 байти,\nостання 0x3FFF", ha="center", fontsize=11)
column(44, "Пам'ять даних", [(11, "регістри r0–r31", BLUE, "0x0000"),
                              (11, "64 регістри\nвводу-виводу", GREY, "0x0020"),
                              (11, "160 розширених\nрегістрів", GREY, "0x0060"),
                              (30, "SRAM 2 КіБ\nзмінні (.dseg)", GREEN, "0x0100"),
                              (13, "стек росте вгору,\nдо менших адрес", GREEN, "")])
ax.text(43, 18.5, "0x08FF", ha="right", va="center", fontsize=11, fontfamily="DejaVu Sans Mono")
ax.text(55, 7, "адреси в байтах;\nld, st, lds, sts", ha="center", fontsize=11)
column(75, "EEPROM: 1 КіБ", [(74, "налаштування,\nлічильники,\nщо переживають\nвимкнення", AMBER, "0x000")])
ax.text(86, 7, "окремий простір;\nдоступ через регістри\nEEAR, EEDR, EECR", ha="center", fontsize=11)
save(fig, __file__)
