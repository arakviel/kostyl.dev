import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, canvas, plt, save  # noqa: E402

fig, ax = canvas(11.5, 5.4)


def band(y, parts):
    x = 22
    for width, color, text in parts:
        ax.add_patch(plt.Rectangle((x, y), width, 13, fc=color, ec="#1E293B", lw=1.1))
        ax.text(x + width / 2, y + 6.5, text, ha="center", va="center", fontsize=11.5)
        x += width


def event(x, y, text):
    ax.annotate(text, xy=(x, y + 13), xytext=(x, y + 20.5), ha="center", va="bottom", fontsize=11,
                arrowprops=dict(arrowstyle="-|>", color="#1E293B", lw=1.2))


ax.text(1, 77.5, "Опитування", fontsize=13.5, fontweight="bold", va="center")
band(71, [(42, AMBER, "читає стан, читає стан, читає стан …"), (12, GREEN, "обмін"), (22, GREY, "інша робота")])
event(64, 71, "пристрій готовий")

ax.text(1, 47.5, "Переривання", fontsize=13.5, fontweight="bold", va="center")
band(41, [(42, GREY, "корисна робота"), (12, BLUE, "обробник"), (22, GREY, "корисна робота")])
event(64, 41, "сигнал IRQ")

ax.text(1, 17.5, "DMA", fontsize=13.5, fontweight="bold", va="center")
band(11, [(8, BLUE, "старт"), (56, GREY, "корисна робота"), (12, BLUE, "обробник")])
event(86, 11, "весь блок перенесено")
ax.add_patch(plt.Rectangle((30, 1), 56, 8, fc=GREEN, ec="#1E293B", lw=1.1))
ax.text(58, 5, "контролер DMA сам копіює блок у RAM", ha="center", va="center", fontsize=11.5)

ax.annotate("", xy=(99, 96), xytext=(22, 96), arrowprops=dict(arrowstyle="-|>", color="#1E293B", lw=1.3))
ax.text(22, 97.5, "час процесора (схема, не в масштабі)", fontsize=11.5, va="bottom")

save(fig, __file__)
