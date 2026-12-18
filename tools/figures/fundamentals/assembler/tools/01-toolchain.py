"""Ланцюжок інструментів: від тексту до запуску та що чим дивитися."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[5] / "tools/figures"))
from _style import *  # noqa: F401,F403
from _style import AMBER, BLUE, GREEN, GREY, INK, arrow, box, canvas, save

fig, ax = canvas(13, 6.6)
rows = [
    ("Windows", 80, ["calc.asm", "ml64 /c", "calc.obj\n(COFF)", "link або cl", "app.exe\n(PE)"], ["dumpbin /disasm", "cdb, Visual Studio"]),
    ("Linux", 46, ["calc.asm", "nasm -f elf64", "calc.o\n(ELF)", "g++ або ld", "app\n(ELF)"], ["objdump, nm, readelf", "GDB"]),
    ("AVR", 12, ["calc.asm", "avra", "calc.hex\n(Intel HEX)", "", "симулятор"], ["avr-objdump -D", "simavr + avr-gdb"]),
]
xs = [11, 28, 45, 62, 79]
ws = [12, 14, 14, 13, 14]
kinds = ["text", "tool", "file", "tool", "file"]
fc = {"text": GREY, "tool": AMBER, "file": BLUE}
for name, y, items, tools in rows:
    ax.text(0, y + 6, name, fontsize=14, weight="bold", va="center")
    for x, w, text, kind in zip(xs, ws, items, kinds):
        if not text:
            continue
        box(ax, x, y, w, 13, text, fc=fc[kind], mono=True, size=10.5)
    for a, b in zip(range(4), range(1, 5)):
        if items[b] and items[a]:
            arrow(ax, xs[a] + ws[a] + 0.8, y + 6.5, xs[b] - 0.8, y + 6.5)
    ax.text(xs[2] + 7, y - 4.5, tools[0], ha="center", va="center", fontsize=10.5, family="DejaVu Sans Mono")
    ax.text(xs[4] + 7, y - 4.5, tools[1], ha="center", va="center", fontsize=10.5, family="DejaVu Sans Mono")
    ax.plot([xs[2] + 7, xs[2] + 7], [y, y - 2], color=INK, lw=1)
    ax.plot([xs[4] + 7, xs[4] + 7], [y, y - 2], color=INK, lw=1)
ax.text(50, 98, "Що виконує кожен крок і чим дивитися на результат", ha="center", fontsize=14, weight="bold")
save(fig, __file__)
