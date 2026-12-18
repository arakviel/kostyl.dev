"""Спільне для картинок лекції 6: ряди бітів у клітинках (координати — у клітинках, однаковий масштаб)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import *  # noqa: E402,F401,F403
from _style import INK, plt, Rectangle, FancyArrowPatch  # noqa: E402

MONO = "DejaVu Sans Mono"
RED_INK, GREEN_INK, BLUE_INK, MUTED = "#B91C1C", "#15803D", "#1D4ED8", "#475569"


def grid(width, height, unit=0.5):
    """Полотно width × height клітинок; unit — дюймів на клітинку."""
    fig, ax = plt.subplots(figsize=(width * unit, height * unit))
    fig.subplots_adjust(0, 0, 1, 1)
    ax.set_xlim(0, width)
    ax.set_ylim(0, height)
    ax.axis("off")
    return fig, ax


def cell(ax, x, y, text, fc="white", size=16, w=1.0, h=1.0, color=INK, weight="normal", ec=INK, lw=1.2):
    ax.add_patch(Rectangle((x, y), w, h, fc=fc, ec=ec, lw=lw))
    ax.text(x + w / 2, y + h / 2, text, ha="center", va="center", fontsize=size, fontfamily=MONO,
            color=color, fontweight=weight)


def bits(ax, x, y, value, n=8, fills=None, size=16, gap=0.4):
    """Ряд із n бітів value (старший ліворуч), із проміжком між тетрадами. Повертає x центрів клітинок."""
    centers = []
    for i, ch in enumerate(format(value, f"0{n}b")):
        cx = x + i + gap * (i // 4)
        cell(ax, cx, y, ch, fc=(fills[i] if fills else "white"), size=size)
        centers.append(cx + 0.5)
    return centers


def text(ax, x, y, s, size=13, ha="left", color=INK, mono=False, weight="normal"):
    ax.text(x, y, s, ha=ha, va="center", fontsize=size, color=color, fontweight=weight,
            fontfamily=MONO if mono else "DejaVu Sans", linespacing=1.35)


def arrow(ax, p, q, color=INK, rad=0.0, lw=1.5, ls="-"):
    ax.add_patch(FancyArrowPatch(p, q, arrowstyle="-|>", mutation_scale=14, lw=lw, color=color, ls=ls,
                                 connectionstyle=f"arc3,rad={rad}", shrinkA=2, shrinkB=2))
