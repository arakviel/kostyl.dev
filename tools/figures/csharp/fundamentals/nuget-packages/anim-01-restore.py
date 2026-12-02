"""Покроково: dotnet restore — від PackageReference до obj/project.assets.json (uk-app)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from matplotlib.patches import FancyArrowPatch, FancyBboxPatch  # noqa: E402

from _style import AMBER, BLUE, GREEN, GREY, INK, save_steps  # noqa: E402

MUTED = "#475569"
# (активний крок, у кеші є пакети, є project.assets.json, підпис)
STEPS = [
    (0, False, False, "Початок: у uk-app.csproj записано PackageReference на Humanizer.Core.uk 3.0.10. Кеш порожній."),
    (1, False, False, "restore читає .csproj і будує граф: Humanizer.Core.uk 3.0.10 залежить від Humanizer.Core 3.0.10."),
    (2, False, False, "Для кожного пакета перевіряється ~/.nuget/packages: потрібних пакетів там немає."),
    (3, True, False, "Пакети завантажуються з nuget.org (дві .nupkg) і розпаковуються в кеш."),
    (4, True, True, "Записується obj/project.assets.json: які assembly з кеша підключити до компіляції."),
    (5, True, True, "build бере assembly з кеша за шляхами з project.assets.json. Наступний restore нічого не качає."),
]
LABELS = ["1. .csproj", "2. граф", "3. кеш?", "4. nuget.org", "5. assets", "6. build"]


def box(ax, x, y, w, h, text, fc, mono=True, size=13, ec=INK, lw=1.5):
    ax.add_patch(FancyBboxPatch((x, y), w, h, boxstyle="round,pad=0.4,rounding_size=1.6", fc=fc, ec=ec, lw=lw))
    ax.text(x + w / 2, y + h / 2, text, ha="center", va="center", fontsize=size,
            fontfamily="DejaVu Sans Mono" if mono else "DejaVu Sans", linespacing=1.3)


def arrow(ax, p, q, color=MUTED, lw=2.0, style="-|>", ls="-"):
    ax.add_patch(FancyArrowPatch(p, q, arrowstyle=style, mutation_scale=16, lw=lw, color=color, ls=ls))


def draw(ax, state):
    step, cached, assets, caption = state
    for i, label in enumerate(LABELS):
        box(ax, 3 + i * 16, 86, 14.5, 8, label, AMBER if i == step else GREY, mono=False, size=10.5,
            ec="#D97706" if i == step else INK, lw=2.2 if i == step else 1.2)
    box(ax, 3, 52, 24, 20, "uk-app.csproj\nHumanizer.Core.uk\n3.0.10", GREEN, size=11.5)
    box(ax, 38, 52, 26, 20, "nuget.org", BLUE, mono=False, size=14)
    cache_text = "~/.nuget/packages\n" + ("humanizer.core\nhumanizer.core.uk" if cached else "(порожньо)")
    box(ax, 38, 16, 26, 26, cache_text, GREEN if cached else "white", size=10.5)
    box(ax, 74, 52, 23, 20, "obj/project\n.assets.json" if assets else "obj/\n(порожньо)", GREEN if assets else "white", size=11)
    box(ax, 74, 16, 23, 20, "build:\nкомпіляція", GREY, size=11.5)
    if step == 3:
        arrow(ax, (27, 62), (36, 62))
    if step == 2:
        arrow(ax, (27, 56), (38, 40), color="#DC2626")
    if step == 3:
        arrow(ax, (51, 51), (51, 43), color="#16A34A", lw=2.6)
    if step >= 4:
        arrow(ax, (64, 40), (74, 53), ls="--")
        arrow(ax, (85.5, 51), (85.5, 38))
    if step == 5:
        arrow(ax, (64, 28), (72, 28), color="#16A34A", lw=2.4, style="<|-")
    ax.text(50, 5, caption, ha="center", va="center", fontsize=12.5,
            bbox=dict(fc=AMBER, ec="none", boxstyle="round,pad=0.5"))


steps = [(s, 4.0) for s in STEPS]
steps[-1] = (STEPS[-1], 5.5)
save_steps(__file__, steps, draw, poster=-1)
