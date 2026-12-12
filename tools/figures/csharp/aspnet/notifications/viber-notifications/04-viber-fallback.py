import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, plt, save  # noqa: E402,F401

fig, ax = canvas(12, 4.6)
box(ax, 1, 62, 22, 24, "Запит агрегатору\nviber + sms\n(гібридна відправка)", BLUE)
box(ax, 36, 62, 24, 24, "Спершу Viber\nчекаємо доставку\nдо hybrid_ttl секунд", AMBER)
box(ax, 76, 62, 23, 24, "Доставлено у Viber\nSMS не відправляється", GREEN)
box(ax, 36, 8, 24, 24, "Не доставлено:\nнемає Viber,\nтелефон офлайн", RED)
box(ax, 76, 8, 23, 24, "Той самий номер\nотримує SMS\n(окремий текст)", BLUE)
arrow(ax, 24, 74, 35, 74)
arrow(ax, 61, 74, 75, 74, "доставлено")
arrow(ax, 48, 61, 48, 34)
arrow(ax, 61, 20, 75, 20, "резерв")
save(fig, __file__)
