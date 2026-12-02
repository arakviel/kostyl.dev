"""Що компілятор генерує з top-level коду залежно від return і await (signatures/*.cs, ilspycmd -il)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, INK, box, canvas, save  # noqa: E402

MUTED = "#475569"
ROWS = [
    ("лише оператори", "Console.WriteLine(\"void\");", "void <Main>$(string[] args)", "точка входу"),
    ("return 3;", "Console.WriteLine(\"int\");\nreturn 3;", "int <Main>$(string[] args)", "точка входу"),
    ("await", "await Task.Delay(1);", "Task <Main>$(string[] args)", "+ <Main> чекає на Task"),
    ("await і return", "await Task.Delay(1);\nreturn 3;", "Task<int> <Main>$(string[] args)", "+ <Main> повертає int"),
]
fig, ax = canvas(15, 5.2)
for x, t in [(2, "у top-level коді"), (30, "код"), (56, "метод, який генерує компілятор"), (86, "хто точка входу")]:
    ax.text(x, 94, t, fontsize=12.5, fontweight="bold", va="center")
for r, (feature, code, sig, note) in enumerate(ROWS):
    y = 76 - r * 21
    box(ax, 1.5, y - 7, 25, 14, feature, fc=BLUE, mono=True, size=12.5)
    box(ax, 28.5, y - 7, 25, 14, code, fc=GREY, mono=True, size=10.5, align="left")
    box(ax, 56, y - 7, 28, 14, sig, fc=GREEN, mono=True, size=11)
    ax.text(86, y, note, fontsize=11, va="center", color=MUTED)
ax.set_ylim(2, 100)
save(fig, __file__)
