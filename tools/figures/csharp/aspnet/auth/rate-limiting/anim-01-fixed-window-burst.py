"""Анімація 1: Покроковий крайовий ефект Fixed Window (10 запитів за 10 секунд при ліміті 5/хв)."""
import sys
from pathlib import Path
from matplotlib.patches import FancyBboxPatch

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, box, save_steps

steps = [
    ({"step": 1, "title": "1. Вікно 1 (00:00–00:54): трафіку немає, лічильник = 0 / 5", "w1": 0, "w2": 0, "reset": False, "alert": False}, 2.2),
    ({"step": 2, "title": "2. О 00:55–00:59 приходять 5 запитів -> усі 200 OK (лічильник = 5 / 5)", "w1": 5, "w2": 0, "reset": False, "alert": False}, 2.6),
    ({"step": 3, "title": "3. О 01:00 починається Вікно 2 -> лічильник скидається до 0!", "w1": 5, "w2": 0, "reset": True, "alert": False}, 2.4),
    ({"step": 4, "title": "4. О 01:00–01:04 приходять ще 5 запитів -> знову всі 200 OK!", "w1": 5, "w2": 5, "reset": True, "alert": False}, 2.6),
    ({"step": 5, "title": "5. Результат: 10 запитів за 10 секунд — удвічі більше ліміту 5 / хв", "w1": 5, "w2": 5, "reset": True, "alert": True}, 3.2),
]


def draw(ax, s):
    ax.text(50, 91, "Fixed Window: як виникає крайовий ефект", ha="center",
            fontsize=17, fontweight="bold", color=INK)
    ax.text(50, 82, s["title"], ha="center", fontsize=13.5,
            color="#DC2626" if s["alert"] else ACCENT, fontweight="bold")

    # Два вікна
    ax.add_patch(FancyBboxPatch((4, 24), 43, 46, boxstyle="round,pad=0.3,rounding_size=2",
                                fc="#F8FAFC", ec="#94A3B8", lw=1.6))
    ax.add_patch(FancyBboxPatch((53, 24), 43, 46, boxstyle="round,pad=0.3,rounding_size=2",
                                fc="#F8FAFC", ec="#94A3B8", lw=1.6))

    ax.text(25.5, 64, "Вікно 1 (00:00 – 01:00)", ha="center", fontsize=13, fontweight="bold", color=INK)
    ax.text(74.5, 64, "Вікно 2 (01:00 – 02:00)", ha="center", fontsize=13, fontweight="bold", color=INK)

    if s["alert"]:
        ax.add_patch(FancyBboxPatch((30, 20), 40, 52, boxstyle="round,pad=0.2,rounding_size=2",
                                    fc=RED, ec="#DC2626", lw=2.2, ls="--", alpha=0.55))

    # Вертикальна межа 01:00
    line_color = "#DC2626" if s["reset"] else "#94A3B8"
    ax.plot([50, 50], [18, 74], color=line_color, lw=2.4, ls=":")
    ax.text(50, 12, "01:00 (скидання лічильника)" if s["reset"] else "01:00",
            ha="center", fontsize=12, fontweight="bold", color=line_color)

    # Стовпчики запитів у Вікні 1
    for i in range(s["w1"]):
        x = 32 + i * 2.8
        box(ax, x, 30, 2.0, 24, "", fc=ACCENT, ec=INK, lw=1.0)
    # Стовпчики запитів у Вікні 2
    for i in range(s["w2"]):
        x = 55 + i * 2.8
        box(ax, x, 30, 2.0, 24, "", fc=ACCENT, ec=INK, lw=1.0)

    # Лічильники
    c1 = f"Лічильник: {s['w1']} / 5"
    c2 = f"Лічильник: {s['w2']} / 5" if s["reset"] else "Ще не почалося"
    box(ax, 8, 34, 21, 14, c1, fc=GREEN if s["w1"] == 5 else GREY, size=12, weight="bold")
    box(ax, 72, 34, 21, 14, c2, fc=GREEN if s["w2"] == 5 else GREY, size=12, weight="bold")

    if s["alert"]:
        box(ax, 24, 2, 52, 9, "За 00:55–01:04 пройшло 10 запитів (2x ліміту)!",
            fc=RED, ec="#DC2626", size=12.5, weight="bold")


save_steps(__file__, steps, draw, poster=-1)
