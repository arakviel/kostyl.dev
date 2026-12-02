"""Вміст пакета Humanizer.Core 3.0.10 (unzip -l з samples/csharp/fundamentals/16-nuget/README.md)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(13, 6.2)
ax.text(2, 96, "Humanizer.Core.3.0.10.nupkg — це zip-архів", fontsize=15, fontweight="bold", va="center")

ROWS = [
    ("Humanizer.Core.nuspec", "метадані: id, версія, залежності, ліцензія", GREY),
    ("lib/net10.0/Humanizer.dll", "assembly для net10.0 (її візьме проєкт на net10.0)", GREEN),
    ("lib/net8.0/Humanizer.dll", "для net8.0", GREEN),
    ("lib/netstandard2.0/Humanizer.dll", "для netstandard2.0 і старих платформ", GREEN),
    ("lib/net48/Humanizer.dll", "для .NET Framework 4.8", GREEN),
    ("buildTransitive/Humanizer.Core.targets", "MSBuild-файл, що підключається до проєкту", AMBER),
    ("analyzers/dotnet/roslyn4.14/cs/…dll", "Roslyn-аналізатор, працює під час build", BLUE),
    (".signature.p7s", "підпис автора пакета", RED),
]
y = 86
for name, note, color in ROWS:
    box(ax, 2, y - 4.2, 41, 8.4, name, fc=color, mono=True, size=11.5, align="left")
    ax.text(46, y, note, fontsize=12.5, va="center")
    y -= 10
ax.text(98, 2, "Файл .nupkg можна розпакувати будь-яким zip-архіватором", fontsize=11.5, ha="right", color="#475569")
save(fig, __file__)
