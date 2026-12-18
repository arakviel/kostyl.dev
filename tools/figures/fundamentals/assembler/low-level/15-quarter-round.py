import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, RED, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(12, 5.0)
ax.text(1, 96, "Чверть-раунд ChaCha20: лише add, xor і rol", fontsize=14, fontweight="bold", va="center")
steps = [("a += b", "add eax, edx", BLUE), ("d ^= a", "xor r9d, eax", GREEN), ("d <<<= 16", "rol r9d, 16", AMBER),
         ("c += d", "add r8d, r9d", BLUE), ("b ^= c", "xor edx, r8d", GREEN), ("b <<<= 12", "rol edx, 12", AMBER)]
steps2 = [("a += b", "add eax, edx", BLUE), ("d ^= a", "xor r9d, eax", GREEN), ("d <<<= 8", "rol r9d, 8", AMBER),
          ("c += d", "add r8d, r9d", BLUE), ("b ^= c", "xor edx, r8d", GREEN), ("b <<<= 7", "rol edx, 7", AMBER)]
for row, (data, y) in enumerate(((steps, 58), (steps2, 18))):
    for i, (op, asm, color) in enumerate(data):
        x = 1 + i * 16.3
        box(ax, x, y, 15, 26, f"{op}\n\n{asm}", fc=color, size=10.5)
        if i < 5:
            arrow(ax, x + 15.4, y + 13, x + 16.2, y + 13, lw=1.2)
ax.text(1, 90, "перша половина", fontsize=11.5, va="center")
ax.text(1, 50, "друга половина", fontsize=11.5, va="center")
save(fig, __file__)
