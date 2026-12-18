import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import *  # noqa: E402,F403

fig, ax = canvas(12, 4.6)
columns = [("Windows: MASM", [("calc.asm, main.cpp", AMBER), ("Visual Studio: ml64, cl, link", BLUE), ("Windows x64", GREY), ("процесор x86-64", GREEN)]),
           ("WSL2 або Linux: NASM", [("calc.asm, main.cpp", AMBER), ("nasm, g++, gdb", BLUE), ("Linux (у Windows: WSL2)", GREY), ("процесор x86-64", GREEN)]),
           ("macOS: NASM", [("calc.asm, main.cpp", AMBER), ("nasm, g++ для x86-64, qemu", BLUE), ("Linux ARM64 у Docker", GREY), ("процесор ARM64", RED)])]
for i, (title, layers) in enumerate(columns):
    x = 1 + i * 33.6
    ax.text(x + 15.5, 93, title, ha="center", fontsize=12.5, fontweight="bold")
    for k, (text, color) in enumerate(layers):
        box(ax, x, 68 - k * 20, 31, 15, text, fc=color, size=11.5)
save(fig, __file__)
