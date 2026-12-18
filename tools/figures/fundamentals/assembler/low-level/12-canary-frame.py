import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, RED, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(12, 6.2)
ax.text(1, 97, "Кадр функції copy_name: від молодших адрес до старших", fontsize=14, fontweight="bold", va="center")
def frame(x, title, cells):
    ax.text(x + 17, 90, title, fontsize=12.5, ha="center", fontweight="bold")
    y = 74
    for text, color in cells:
        box(ax, x, y, 34, 11, text, fc=color, size=11.5, mono=True)
        y -= 12.5
normal = [("buffer[8]  (rbp-16)", BLUE), ("канарка  (rbp-8)", AMBER), ("збережений rbp", GREY), ("адреса повернення", GREY), ("кадр main", GREY)]
broken = [("AAAAAAAA", RED), ("AAAAAAAA  канарка зіпсована", RED), ("AAAAAAAA", RED), ("AAAAAAAA", RED), ("кадр main", GREY)]
frame(2, "Нормальне виконання", normal)
frame(38, "Рядок довший за буфер", broken)
box(ax, 79.5, 55, 18, 22, "перевірка\nперед ret:\nканарка ≠\nзразок", fc=AMBER, size=10.5)
arrow(ax, 73, 66, 78.5, 66)
box(ax, 79.5, 18, 18, 22, "виклик\n__stack_chk_fail:\nпрограму\nзавершено", fc=RED, size=10)
arrow(ax, 88.5, 54.5, 88.5, 40.5)
ax.text(2, 4, "Буфер переповнюється в бік старших адрес: спершу псується канарка, потім збережений rbp і адреса повернення.", fontsize=11, va="center")
save(fig, __file__)
