"""Одна інструкція до і після лінкера: адреса змінної bonus (NASM, Linux)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[5] / "tools/figures"))
from _style import *  # noqa: F401,F403
from _style import AMBER, BLUE, GREEN, GREY, INK, arrow, box, canvas, save

fig, ax = canvas(13, 6.2)
ax.text(50, 96, "add rax, [bonus]: як лінкер дописує адресу", ha="center", fontsize=14, weight="bold")

box(ax, 2, 62, 44, 22, "edges.o: calc + 8\n48 03 05  00 00 00 00", fc=GREY, mono=True, size=12)
ax.text(2, 57, "відстань ще невідома: чотири нулі", ha="left", fontsize=11)
box(ax, 2, 28, 44, 20, "запис переміщення:\nзсув +0xB, R_X86_64_PC32,\nсимвол .data − 4", fc=AMBER, mono=True, size=11)
arrow(ax, 40, 62, 40, 49.5)

box(ax, 54, 62, 44, 22, "edges: 0x1268\n48 03 05  a1 2d 00 00", fc=GREEN, mono=True, size=12)
ax.text(54, 57, "відстань записана: 0x00002da1", ha="left", fontsize=11)
box(ax, 54, 22, 44, 28, "наступна інструкція  0x126f\n+ 0x2da1\n= 0x4010 = адреса bonus", fc=BLUE, mono=True, size=12)
arrow(ax, 92, 62, 92, 51.5)

arrow(ax, 47, 73, 53, 73, label="лінкер", size=11)
arrow(ax, 47, 38, 53, 38)
ax.text(50, 12, "MASM і dumpbin: ті самі чотири байти 00 00 00 00 у .obj (REL32 для bonus),\nа в app.exe там 31 91 16 00", ha="center", fontsize=11)
save(fig, __file__)
