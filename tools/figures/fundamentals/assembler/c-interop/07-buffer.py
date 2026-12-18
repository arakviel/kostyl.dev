"""Два шляхи тексту до екрана: через буфер бібліотеки C і напряму до ОС."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(12, 3.8)
box(ax, 1, 39, 18, 22, "calc", fc=GREY, size=14, mono=True)
box(ax, 38, 68, 26, 22, "printf:\nбуфер бібліотеки C", fc=AMBER, size=12.5)
box(ax, 38, 10, 26, 22, "syscall write\nабо WriteFile", fc=BLUE, size=12.5)
box(ax, 80, 39, 19, 22, "stdout\n(екран, канал)", fc=GREEN, size=12.5)
arrow(ax, 20, 56, 37, 74)
ax.text(24, 76, "1-й виклик", fontsize=11.5, ha="center")
arrow(ax, 20, 44, 37, 26)
ax.text(24, 18, "2-й виклик", fontsize=11.5, ha="center")
arrow(ax, 65, 74, 79, 56)
ax.text(78, 78, "пізніше, коли буфер\nспорожнять", fontsize=11.5, ha="center", va="center")
arrow(ax, 65, 26, 79, 44)
ax.text(78, 18, "одразу", fontsize=11.5, ha="center", va="center")
save(fig, __file__)
