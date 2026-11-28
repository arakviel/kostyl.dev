"""Анімація 2: Покроковий обхід графа ReBAC — чи може user:dave читати document:1?"""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, save_steps

steps = [
    ({"step": 1, "subtitle": "Запит: CheckAsync(userId: 'dave', 'document', '1', 'viewer')", "msg": "Крок 1: шукаємо прямий кортеж document:1#viewer|editor|owner@user:dave"}, 2.5),
    ({"step": 2, "subtitle": "Прямого кортежу для user:dave не знайдено — перевіряємо групи", "msg": "Крок 2: знаходимо групи Дейва -> знайдено team:engineering#member@user:dave"}, 2.6),
    ({"step": 3, "subtitle": "Перевіряємо, чи має team:engineering#member доступ до document:1", "msg": "Крок 3: знайдено кортеж document:1#viewer@team:engineering#member"}, 2.6),
    ({"step": 4, "subtitle": "Шлях у графі знайдено: user:dave -> team:engineering -> document:1", "msg": "Результат: CheckAsync(...) == true -> 200 OK"}, 3.0),
]


def draw(ax, s):
    st = s["step"]
    ax.text(50, 91, "ReBAC: покроковий пошук шляху в графі відносин", ha="center",
            fontsize=17, fontweight="bold", color=INK)
    ax.text(50, 82, s["subtitle"], ha="center", fontsize=13, fontweight="bold",
            color="#16A34A" if st == 4 else ACCENT)

    # Вузли графа
    dave_fc = GREEN if st >= 2 else BLUE
    team_fc = GREEN if st >= 2 else GREY
    doc_fc  = GREEN if st >= 3 else GREY

    box(ax, 6,  38, 22, 22, "user:dave", fc=dave_fc, ec=INK, mono=True, size=13, weight="bold")
    box(ax, 39, 38, 24, 22, "team:engineering", fc=team_fc, ec=INK, mono=True, size=12, weight="bold")
    box(ax, 74, 38, 20, 22, "document:1", fc=doc_fc, ec=INK, mono=True, size=13, weight="bold")

    # Пряма пунктирна стрілка (крок 1 — не знайдено)
    arrow(ax, 17, 61, 84, 61, label="прямий доступ? НІ" if st >= 1 else None,
          size=11.5, color="#DC2626" if st == 1 else "#94A3B8", ls="--", rad=-0.16)

    # Ребро user:dave -> team:engineering (крок 2)
    c_e1 = "#16A34A" if st >= 2 else "#CBD5E1"
    arrow(ax, 28.5, 49, 38.5, 49, label="member", size=11.5, color=c_e1, lw=2.6 if st >= 2 else 1.4)

    # Ребро team:engineering -> document:1 (крок 3)
    c_e2 = "#16A34A" if st >= 3 else "#CBD5E1"
    arrow(ax, 63.5, 49, 73.5, 49, label="viewer", size=11.5, color=c_e2, lw=2.6 if st >= 3 else 1.4)

    # Нижній статус
    box(ax, 8, 8, 84, 14, s["msg"],
        fc=GREEN if st == 4 else (AMBER if st == 1 else BLUE),
        ec="#16A34A" if st == 4 else (ACCENT if st > 1 else "#D97706"),
        size=12, weight="bold")


save_steps(__file__, steps, draw, poster=-1)
