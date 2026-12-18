"""Будова об'єктного та виконуваного файлів: ELF (Linux) і COFF/PE (Windows)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[5] / "tools/figures"))
from _style import *  # noqa: F401,F403
from _style import AMBER, BLUE, GREEN, GREY, INK, arrow, box, canvas, save

fig, ax = canvas(13, 6.8)
cols = [
    ("edges.o (ELF)", 1, [("заголовок ELF\n7f 45 4c 46", GREY), (".data   8 байтів", GREEN), (".text  16 байтів", BLUE),
                          (".symtab: bonus, calc", AMBER), (".rela.text: 1 запис", AMBER)]),
    ("edges (ELF, виконуваний)", 51, [("заголовок ELF\n7f 45 4c 46", GREY), ("заголовки сегментів\n13 штук", GREY), (".text", BLUE),
                          (".rodata", GREEN), (".data, .bss", GREEN)]),
    ("edges.obj (COFF)", 26, [("заголовок COFF\n64 86 = x64", GREY), (".text$mn  16 байтів", BLUE), (".data  8 байтів", GREEN),
                              (".debug$S", GREY), ("таблиця символів\nпереміщення REL32", AMBER)]),
    ("edges.exe (PE)", 76, [("заголовок DOS: MZ\ne_lfanew = 0x100", GREY), ("сигнатура PE\n50 45 00 00", GREY), ("заголовки секцій\n6 штук", GREY),
                            (".text, .rdata", BLUE), (".data, .pdata, .reloc", GREEN)]),
]
for title, x, items in cols:
    ax.text(x + 11.5, 95, title, ha="center", fontsize=12, weight="bold")
    y = 82
    for text, color in items:
        box(ax, x, y - 11, 23, 12, text, fc=color, size=10.5)
        y -= 16
ax.text(50, 2, "Ліворуч об'єктні файли (ще не готові до запуску), праворуч виконувані", ha="center", fontsize=11)
save(fig, __file__)
