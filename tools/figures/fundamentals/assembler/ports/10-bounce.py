"""Рівень на PD2 і на PB5: події з samples/.../09-ports/avr/press.txt, реакція — з виводу portlog."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, plt, save  # noqa: E402

# перше натискання: мікросекунди та рівень, який подано на PD2
button = [(0, 1), (1000, 0), (1100, 1), (1200, 0), (1350, 1), (1500, 0)]
# зміни PORTB (мс, стан світлодіода), виведені portlog
naive = [(0, 0), (1.000, 1), (1.200, 0), (1.500, 1)]
debounced = [(0, 0), (21.001, 1)]

fig, axes = plt.subplots(3, 1, figsize=(11, 6.2))


def step(ax, points, end, color, title):
    x = [p[0] for p in points] + [end]
    y = [p[1] for p in points] + [points[-1][1]]
    ax.step(x, y, where="post", color=color, lw=2.2)
    ax.set_ylim(-0.25, 1.3)
    ax.set_yticks([0, 1])
    ax.set_title(title, loc="left", fontsize=13)
    ax.spines[["top", "right"]].set_visible(False)


step(axes[0], [(t / 1000, v) for t, v in button], 3, "#1E293B",
     "Вхід PD2: контакти кнопки перші 0,5 мс після натискання (0 — замкнено)")
step(axes[1], naive, 3, "#DC2626", "toggle-naive.asm: світлодіод перемкнувся тричі")
step(axes[2], debounced, 25, ACCENT, "toggle.asm: одне перемикання через 20 мс (зверніть увагу на шкалу часу)")
for ax, end in zip(axes, (3, 3, 25)):
    ax.set_xlim(0, end)
    ax.set_xlabel("час, мс", fontsize=11)
fig.tight_layout(h_pad=1.2)

save(fig, __file__)
