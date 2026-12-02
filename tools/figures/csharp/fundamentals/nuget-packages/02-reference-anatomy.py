"""Анатомія PackageReference і директиви #:package."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, anatomy, save  # noqa: E402

LINES = [
    '<PackageReference Include="Humanizer.Core" Version="3.0.10" />',
    "",
    "#:package Humanizer.Core@3.0.10",
]
MARKS = [(0, 1, 16, GREY), (0, 28, 14, GREEN), (0, 53, 6, AMBER),
         (2, 0, 9, GREY), (2, 10, 14, GREEN), (2, 26, 6, AMBER)]
NOTES = [
    (0, 8, "PackageReference — рядок у .csproj", 22, 98, "center"),
    (0, 34, "id пакета на nuget.org", 56, 98, "center"),
    (0, 55, "версія: мінімальна, що підійде", 88, 98, "center"),
    (2, 4, "директива у file-based програмі", 20, 28, "center"),
    (2, 17, "той самий id", 52, 28, "center"),
    (2, 28, "версія після @", 78, 28, "center"),
]
fig, ax = anatomy(14, 4.2, LINES, MARKS, NOTES, y0=66, step=13, x0=4, size=16, scale=0.96)
ax.set_ylim(15, 103)
save(fig, __file__)
