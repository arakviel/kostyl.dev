"""Анімація 2: Покрокова робота Token Bucket (TokenLimit = 5, +2 токени кожні 5 с)."""
import sys
from pathlib import Path
from matplotlib.patches import FancyBboxPatch

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, save_steps

steps = [
    ({"tokens": 5, "event": "1. Старт: відро повне (5 / 5 токенів)", "status": "Готовий прийняти burst до 5 запитів", "ok": True, "refill": False}, 2.3),
    ({"tokens": 2, "event": "2. Прийшов burst із 3 запитів -> усі 200 OK (-3 токени)", "status": "Залишилося 2 токени у відрі", "ok": True, "refill": False}, 2.5),
    ({"tokens": 0, "event": "3. Ще 2 запити -> 200 OK (-2 токени)", "status": "Відро порожнє (0 / 5)", "ok": True, "refill": False}, 2.4),
    ({"tokens": 0, "event": "4. 6-й запит при порожньому відрі -> 429 Too Many Requests", "status": "Токенів немає, клієнт отримує Retry-After", "ok": False, "refill": False}, 2.6),
    ({"tokens": 2, "event": "5. Минуло 5 секунд -> автопоповнення (+2 токени)", "status": "Тепер у відрі 2 / 5: наступні 2 запити пройдуть", "ok": True, "refill": True}, 2.8),
]


def draw(ax, s):
    ax.text(50, 91, "Token Bucket: TokenLimit = 5, +2 токени кожні 5 с", ha="center",
            fontsize=17, fontweight="bold", color=INK)
    ax.text(50, 82, s["event"], ha="center", fontsize=13.5, fontweight="bold",
            color="#16A34A" if s["ok"] else "#DC2626")

    # Кран зверху
    box(ax, 38, 66, 24, 9, "+2 токени / 5 с" if s["refill"] else "Поповнення: 2 / 5 с",
        fc=BLUE if s["refill"] else GREY, ec=ACCENT if s["refill"] else "#94A3B8", size=12, weight="bold")
    if s["refill"]:
        arrow(ax, 50, 65.5, 50, 56, color=ACCENT, lw=2.4)

    # Стінки відра
    ax.add_patch(FancyBboxPatch((34, 16), 32, 39, boxstyle="round,pad=0.3,rounding_size=2",
                                fc="#F8FAFC", ec=INK, lw=2.2))

    # 5 слотів для токенів
    for i in range(5):
        y = 18.5 + i * 6.8
        filled = i < s["tokens"]
        fc = BLUE if filled else "#F1F5F9"
        ec = ACCENT if filled else "#CBD5E1"
        label = f"Токен {i + 1}" if filled else "порожньо"
        box(ax, 37, y, 26, 5.4, label, fc=fc, ec=ec, size=11.5, weight="bold" if filled else "normal")

    # Статус праворуч / знизу
    box(ax, 20, 4, 60, 9, s["status"],
        fc=GREEN if s["ok"] else RED,
        ec="#16A34A" if s["ok"] else "#DC2626",
        size=12.5, weight="bold")


save_steps(__file__, steps, draw, poster=1)
