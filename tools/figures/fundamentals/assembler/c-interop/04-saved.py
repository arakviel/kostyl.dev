"""Які регістри функція зобов'язана повернути в початковому стані."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, INK, RED, box, canvas, save  # noqa: E402

fig, ax = canvas(12, 5.0)
regs = ["RAX", "RBX", "RCX", "RDX", "RSI", "RDI", "RBP", "RSP", "R8", "R9", "R10", "R11", "R12", "R13", "R14", "R15"]
saved_win = {"RBX", "RSI", "RDI", "RBP", "RSP", "R12", "R13", "R14", "R15"}
saved_lin = {"RBX", "RBP", "RSP", "R12", "R13", "R14", "R15"}


def row(y, title, saved, extra):
    ax.text(1, y + 17, title, fontsize=13.5, weight="bold", va="center")
    for i, r in enumerate(regs):
        x = 1 + i * 6.1
        box(ax, x, y, 5.4, 10, r, fc=AMBER if r in saved else GREEN, mono=True, size=9.5)
    ax.text(1, y - 8, extra, fontsize=12, va="center")


row(60, "Windows x64", saved_win, "XMM6-XMM15 теж зберігає викликана функція; XMM0-XMM5 вільні")
row(18, "System V AMD64", saved_lin, "Усі XMM вільні")
ax.text(1, 99, "Зелений: функція може змінювати.  Жовтий: має повернути початкове значення.", fontsize=12.5, va="center")
save(fig, __file__)
