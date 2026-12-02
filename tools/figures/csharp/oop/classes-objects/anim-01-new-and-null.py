"""Покроково: new, спільне посилання і null (sample: reference-semantics.cs)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, save_steps  # noqa: E402

# (код, змінна a вказує на, змінна b вказує на, об'єкти {id: (колір, текст)}, підпис)
O1 = ("Point #1", "x = 1\ny = 2")
STEPS = [
    ("Point a = new Point();", [], [], "Виконання new: у купі створено об'єкт, змінна a отримала посилання на нього."),
    ("a.x = 1; a.y = 2;", [], [], "Поля об'єкта заповнено. Змінна a лише веде до об'єкта."),
    ("Point b = a;", [], [], "Копіюється посилання, а не об'єкт: a і b вказують на один об'єкт."),
    ("b.x = 100;", [], [], "Зміна через b видна через a: об'єкт один."),
    ("b = new Point();", [], [], "b тепер вказує на новий об'єкт. Перший об'єкт досі доступний через a."),
    ("a = null;", [], [], "На перший об'єкт більше немає посилань: він недосяжний, його прибере збирач сміття."),
]
# стан кожного кроку: a -> id або None, b -> id або None, об'єкти {id: текст}
STATE = [
    ("#1", None, {"#1": "x = 0\ny = 0"}),
    ("#1", None, {"#1": "x = 1\ny = 2"}),
    ("#1", "#1", {"#1": "x = 1\ny = 2"}),
    ("#1", "#1", {"#1": "x = 100\ny = 2"}),
    ("#1", "#2", {"#1": "x = 100\ny = 2", "#2": "x = 0\ny = 0"}),
    (None, "#2", {"#1": "x = 100\ny = 2", "#2": "x = 0\ny = 0"}),
]
Y = {"#1": 52, "#2": 20}


def draw(ax, state):
    idx, code, caption = state
    a, b, objs = STATE[idx]
    box(ax, 2, 88, 52, 9, code, fc="#0F172A", mono=True, size=14, align="left")
    ax.texts[-1].set_color("#E2E8F0")
    ax.text(2, 84, "змінні", fontsize=12, color="#475569")
    ax.text(58, 84, "керована купа", fontsize=12, color="#475569")
    for name, y, target in [("a", 60, a), ("b", 34, b)]:
        box(ax, 2, y, 16, 12, name if target else f"{name}\nnull", fc=BLUE if target else AMBER, mono=True, size=13)
        if target:
            arrow(ax, 18.8, y + 6, 57.5, Y[target] + 9)
    for oid, text in objs.items():
        dead = a != oid and b != oid
        box(ax, 58, Y[oid], 34, 18, text, fc=RED if dead else GREEN, mono=True, size=13)
        ax.text(58.5, Y[oid] + 20.5, ("недосяжний об'єкт " if dead else "об'єкт ") + "Point " + oid, fontsize=11,
                color="#B91C1C" if dead else "#475569")
    ax.text(50, 6, caption, ha="center", va="center", fontsize=12.5,
            bbox=dict(fc=AMBER, ec="none", boxstyle="round,pad=0.5"))


steps = [((i, s[0], s[3]), 4.0) for i, s in enumerate(STEPS)]
steps[-1] = (steps[-1][0], 5.5)
save_steps(__file__, steps, draw, poster=-1)
