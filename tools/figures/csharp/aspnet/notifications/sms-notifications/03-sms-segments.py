import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, plt, save  # noqa: E402,F401

fig, ax = canvas(12, 6.2)


def row(y, title, text, parts, note):
    ax.text(1, y + 14.5, title, fontsize=14, fontweight="bold")
    ax.text(99, y + 14.5, note, fontsize=12.5, ha="right")
    ax.text(1, y + 9.5, text, fontsize=12.5, fontfamily="DejaVu Sans Mono")
    x = 1
    for width, label, color in parts:
        box(ax, x, y, width, 6, label, fc=color, size=12)
        x += width + 2


row(78, "Латиниця: кодування GSM-7", "Your order #42 has been shipped",
    [(48, "31 з 160 символів", GREEN)], "1 SMS")
row(54, "Кирилиця: кодування UCS-2", "Ваше замовлення №42 відправлено",
    [(48, "31 з 70 символів", AMBER)], "1 SMS")
row(30, "Кирилиця, 79 символів: текст ділиться на частини", "Ваше замовлення №42 відправлено. Відстежити посилку можна в особистому кабінеті",
    [(48, "67 символів + 6 октетів службового заголовка", RED), (30, "решта: 12 символів", RED)], "2 SMS")
row(6, "Одна кирилична літера в латинському тексті", "Kоd: 4821   (друга літера — кирилична «о»)",
    [(48, "увесь текст стає UCS-2, межа 70 замість 160", AMBER)], "1 SMS, але запас менший")
save(fig, __file__)
