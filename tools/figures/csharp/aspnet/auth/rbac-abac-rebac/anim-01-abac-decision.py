"""Анімація 1: Покрокова оцінка ABAC для 4 запитів до документів."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, save_steps

steps = [
    ({
        "title": "1. Боб (editor, engineering) -> PUT /api/abac/documents/1",
        "subj": "Суб'єкт: bob\nrole: editor\ndept: engineering\nclearance: internal",
        "res": "Документ #1\nowner: bob\nstatus: draft\ndept: engineering",
        "rule": "isOwner (true) AND\nstatus in {draft, review} (true)",
        "verdict": "context.Succeed() -> 200 OK",
        "ok": True
    }, 2.8),
    ({
        "title": "2. Боб (owner!) -> PUT /api/abac/documents/2 (опублікований)",
        "subj": "Суб'єкт: bob\nrole: editor\ndept: engineering\nclearance: internal",
        "res": "Документ #2\nowner: bob\nstatus: published\ndept: engineering",
        "rule": "isOwner (true) AND\nstatus in {draft, review} (FALSE!)",
        "verdict": "context.Fail() -> 403 (статус published)",
        "ok": False
    }, 2.8),
    ({
        "title": "3. Дейв (engineering) -> GET /api/abac/documents/3 (finance)",
        "subj": "Суб'єкт: dave\nrole: viewer\ndept: engineering\nclearance: public",
        "res": "Документ #3\nowner: carol\nsensitivity: confidential\ndept: finance",
        "rule": "sensitivity == confidential AND\nuserDept != doc.Department",
        "verdict": "context.Fail() -> 403 (інший відділ)",
        "ok": False
    }, 2.8),
    ({
        "title": "4. Аліса (admin, secret) -> GET /api/abac/documents/4 (secret)",
        "subj": "Суб'єкт: alice\nrole: admin\ndept: engineering\nclearance: secret",
        "res": "Документ #4\nowner: alice\nsensitivity: secret\ndept: engineering",
        "rule": "isAdmin (true) ->\nповний доступ до читання",
        "verdict": "context.Succeed() -> 200 OK",
        "ok": True
    }, 2.8),
]


def draw(ax, s):
    ax.text(50, 91, "ABAC у дії: перевірка атрибутів суб'єкта та документа", ha="center",
            fontsize=17, fontweight="bold", color=INK)
    ax.text(50, 82, s["title"], ha="center", fontsize=13, fontweight="bold",
            color="#16A34A" if s["ok"] else "#DC2626")

    box(ax, 5, 42, 27, 30, s["subj"], fc=BLUE, ec=ACCENT, size=11.5, align="left")
    box(ax, 5, 8,  27, 30, s["res"],  fc=AMBER, ec="#D97706", size=11.5, align="left")

    arrow(ax, 32.5, 57, 41.5, 45, color=ACCENT)
    arrow(ax, 32.5, 23, 41.5, 35, color="#D97706")

    box(ax, 42, 24, 28, 32, f"DocumentHandler\n\n{s['rule']}",
        fc="#F8FAFC", ec=INK, size=11.5, weight="bold")

    arrow(ax, 70.5, 40, 74.5, 40, color="#16A34A" if s["ok"] else "#DC2626", lw=2.2)

    box(ax, 75, 28, 22, 24, s["verdict"],
        fc=GREEN if s["ok"] else RED,
        ec="#16A34A" if s["ok"] else "#DC2626",
        size=11.5, weight="bold")


save_steps(__file__, steps, draw, poster=0)
