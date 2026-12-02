"""Покроково: цикл розбору args з greet.cs для --name Олена -v --count 2."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from matplotlib.patches import Rectangle  # noqa: E402

from _style import AMBER, BLUE, GREEN, GREY, INK, RED, box, save_steps  # noqa: E402

MUTED = "#475569"
ARGS = ["--name", "Олена", "-v", "--count", "2"]
# (i, прочитані значення, name, verbose, count, підпис)
STEPS = [
    (0, [], "світ", "false", "1", "i = 0: args[0] — \"--name\". Гілка --name бере значення з наступного слова."),
    (1, [0, 1], "Олена", "false", "1", "++i робить i = 1: name = args[1] = \"Олена\". Слово args[1] використано."),
    (2, [0, 1], "Олена", "false", "1", "ітератор for збільшує i до 2: args[2] — \"-v\", опція без значення."),
    (2, [0, 1, 2], "Олена", "true", "1", "verbose = true. Значення не потрібне, лише i++ у заголовку for."),
    (3, [0, 1, 2], "Олена", "true", "1", "i = 3: args[3] — \"--count\". Знову потрібне значення."),
    (4, [0, 1, 2, 3, 4], "Олена", "true", "2", "++i = 4: int.TryParse(args[4]) дає count = 2. Слово args[4] використано."),
    (5, [0, 1, 2, 3, 4], "Олена", "true", "2", "i = 5 = args.Length: цикл завершено. Далі друкується привітання 2 рази."),
]
CW = 14


def draw(ax, state):
    i, used, name, verbose, count, caption = state
    ax.text(50, 94, "Розбір args: індекс i рухається по масиву", ha="center", fontsize=18, fontweight="bold")
    for k, text in enumerate(ARGS):
        x = 6 + k * (CW + 1.5)
        fc = GREEN if k in used else GREY
        if k == i and i < len(ARGS):
            fc = AMBER
        ax.add_patch(Rectangle((x, 66), CW, 12, fc=fc, ec=INK, lw=1.3))
        ax.text(x + CW / 2, 72, text, ha="center", va="center", fontsize=14, fontfamily="DejaVu Sans Mono")
        ax.text(x + CW / 2, 61.5, f"[{k}]", ha="center", fontsize=12, color=MUTED, fontfamily="DejaVu Sans Mono")
    if i < len(ARGS):
        x = 6 + i * (CW + 1.5) + CW / 2
        ax.text(x, 85, "i", ha="center", fontsize=17, fontfamily="DejaVu Sans Mono", color="#2563EB", fontweight="bold")
        ax.annotate("", xy=(x, 79), xytext=(x, 83), arrowprops=dict(arrowstyle="-|>", color="#2563EB", lw=2))
    else:
        ax.text(6 + len(ARGS) * (CW + 1.5) + 1, 72, "i = 5", fontsize=15, fontfamily="DejaVu Sans Mono",
                color="#2563EB", va="center")
    for j, (label, value) in enumerate([("name", f"\"{name}\""), ("verbose", verbose), ("count", count)]):
        box(ax, 8 + j * 30, 36, 28, 12, f"{label} = {value}", fc="white", mono=True, size=14)
    ax.text(50, 12, caption, ha="center", va="center", fontsize=15, linespacing=1.4,
            bbox=dict(fc=AMBER, ec="none", boxstyle="round,pad=0.6"))


steps = [(s, 3.6) for s in STEPS]
steps[-1] = (STEPS[-1], 5.5)
save_steps(__file__, steps, draw, poster=-1)
