"""Схема 5: Поведінка кількох IAuthorizationHandler — нічого vs Succeed() vs Fail()."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save

fig, ax = canvas(11, 5.2)

ax.text(50, 93, "Як ASP.NET Core об'єднує результати кількох IAuthorizationHandler",
        ha="center", fontsize=12.5, fontweight="bold", color=INK)

rows = [
    (66, "Сценарій 1", "Handler A:\nнічого не викликав", GREY, "#64748B",
     "Handler B:\ncontext.Succeed(req)", GREEN, "#16A34A",
     "Дозволено\n(200 OK)", GREEN, "#16A34A"),
    (38, "Сценарій 2", "Handler A:\ncontext.Succeed(req)", GREEN, "#16A34A",
     "Handler B:\ncontext.Fail()", RED, "#DC2626",
     "ЗАБОРОНЕНО!\nFail перебиває Succeed", RED, "#DC2626"),
    (10, "Сценарій 3", "Handler A:\nнічого не викликав", GREY, "#64748B",
     "Handler B:\nнічого не викликав", GREY, "#64748B",
     "Заборонено\n(403 Forbidden)", AMBER, "#D97706"),
]

for y, name, h1, fc1, ec1, h2, fc2, ec2, res, fcr, ecr in rows:
    ax.text(2, y + 10, name, fontsize=11, fontweight="bold", color=INK)
    box(ax, 15, y, 24, 20, h1, fc=fc1, ec=ec1, size=10, weight="bold")
    ax.text(41.5, y + 10, "+", ha="center", va="center", fontsize=16, fontweight="bold", color=INK)
    box(ax, 44, y, 24, 20, h2, fc=fc2, ec=ec2, size=10, weight="bold")
    arrow(ax, 68.5, y + 10, 73.5, y + 10)
    box(ax, 74, y, 24, 20, res, fc=fcr, ec=ecr, size=10, weight="bold")

save(fig, __file__)
