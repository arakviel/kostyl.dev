"""paddd: чотири суми після кожної ітерації sum_sse для масиву 1, 2, ..., 19."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import BLUE, GREEN, GREY, arrow, box, canvas, save

fig, ax = canvas(12, 6.6)
W, X0 = 11, 28


def lanes(y, values, color, label):
    ax.text(X0 - 2, y + 3.5, label, ha="right", va="center", fontsize=12, fontfamily="DejaVu Sans Mono")
    for i, v in enumerate(values):
        box(ax, X0 + (3 - i) * W + 0.5, y, W - 1, 7, str(v), fc=color, mono=True, size=13)


for i in range(4):
    ax.text(X0 + (3 - i) * W + W / 2, 95, f"елемент {i}", ha="center", fontsize=11.5)
lanes(84, [0, 0, 0, 0], GREY, "xmm0 після pxor")
y = 71
total = [0, 0, 0, 0]
for step in range(4):
    chunk = [step * 4 + i + 1 for i in range(4)]
    total = [a + b for a, b in zip(total, chunk)]
    lanes(y, chunk, BLUE, f"+ a[{step * 4}..{step * 4 + 3}]")
    lanes(y - 8.5, total, GREEN, "xmm0")
    y -= 19.5
ax.text(X0 + 4 * W + 3, 45, "paddd додає\nчотири пари\nокремо:\nперенесення\nміж елементами\nнемає", fontsize=12,
        va="center")
save(fig, __file__)
