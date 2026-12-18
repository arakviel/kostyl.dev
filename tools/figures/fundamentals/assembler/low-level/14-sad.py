import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, RED, arrow, box, canvas, save  # noqa: E402

seed, ref = 12345, []
for _ in range(64):
    seed = (seed * 1103515245 + 12345) & 0xFFFFFFFF
    ref.append((seed >> 16) & 0xFF)
a = ref[27:43]
b = a[:]
b[3] = (b[3] + 2) & 0xFF
b[10] = (b[10] - 3) & 0xFF
d = [abs(x - y) for x, y in zip(a, b)]
assert sum(d) == 5

fig, ax = canvas(12.5, 4.6)
ax.text(1, 96, "psadbw: 16 пар байтів за одну інструкцію", fontsize=14, fontweight="bold", va="center")
for row, (name, vals, y, color) in enumerate([("блок", b, 70, BLUE), ("еталон", a, 52, GREEN), ("|різниця|", d, 34, AMBER)]):
    ax.text(0.5, y + 4.5, name, fontsize=11.5, va="center", fontweight="bold")
    for i, v in enumerate(vals):
        fc = color if (name != "|різниця|" or v == 0) else RED
        box(ax, 12 + i * 5.4, y, 5.0, 9, str(v), fc=fc, size=9.5, mono=True)
ax.plot([12, 12 + 8 * 5.4 - 0.4], [29, 29], color="#1E293B", lw=1.4)
ax.plot([12 + 8 * 5.4 + 0.4, 12 + 16 * 5.4 - 0.4], [29, 29], color="#1E293B", lw=1.4)
ax.text(12 + 4 * 5.4, 22, "сума молодших 8 = 2", ha="center", fontsize=11.5)
ax.text(12 + 12 * 5.4, 22, "сума старших 8 = 3", ha="center", fontsize=11.5)
ax.text(50, 8, "movhlps + paddq складають половини: SAD = 5 (результат програми sad)", ha="center", fontsize=11.5)
save(fig, __file__)
