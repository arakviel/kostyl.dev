import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import *  # noqa: E402,F403

fig, ax = canvas(12, 4.2)
rows = [("BYTE", 1, "8 біт", "byte, sbyte", "al"), ("WORD", 2, "16 біт", "short, char", "ax"),
        ("DWORD", 4, "32 біти", "int, uint", "eax"), ("QWORD", 8, "64 біти", "long, ulong", "rax")]
ax.text(8, 95, "Назва", ha="center", fontsize=12, fontweight="bold")
ax.text(41, 95, "Байти (1 клітинка = 1 байт)", ha="center", fontsize=12, fontweight="bold")
ax.text(77, 95, "Тип у C#", ha="center", fontsize=12, fontweight="bold")
ax.text(92, 95, "Частина RAX", ha="center", fontsize=12, fontweight="bold")
for i, (name, count, bits, cs, reg) in enumerate(rows):
    y = 72 - i * 22
    box(ax, 2, y, 12, 14, name, fc=AMBER, mono=True, weight="bold")
    for k in range(count):
        ax.add_patch(Rectangle((18 + k * 5.0, y), 4.6, 14, fc=BLUE, ec=INK, lw=1.2))
    ax.text(18 + count * 5.0 + 1.5, y + 7, bits, va="center", fontsize=12)
    ax.text(77, y + 7, cs, ha="center", va="center", fontsize=13, fontfamily="DejaVu Sans Mono")
    ax.text(92, y + 7, reg.upper(), ha="center", va="center", fontsize=13, fontfamily="DejaVu Sans Mono")
save(fig, __file__)
