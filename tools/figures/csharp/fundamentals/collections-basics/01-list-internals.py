"""Будова List<T>: поле масиву, Count і Capacity."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, box, canvas, save  # noqa: E402

fig, ax = canvas(13, 5.2)
box(ax, 2, 62, 30, 30, "List<int>\n_size = 3\n(Count)", fc=BLUE, mono=True, size=12.5)
ax.text(17, 54, "об'єкт у керованій купі", ha="center", fontsize=11, color="#475569")
values = ["10", "20", "30", "", "", "", "", ""]
for i, v in enumerate(values):
    box(ax, 40 + i * 7.4, 62, 6.6, 18, v, fc=GREEN if v else "white", mono=True, size=13)
    ax.text(43.3 + i * 7.4, 57, str(i), ha="center", fontsize=10.5, color="#475569")
ax.annotate("", xy=(40, 74), xytext=(33, 74), arrowprops=dict(arrowstyle="-|>", lw=1.8, color="#1E293B"))
ax.text(40, 94, "_items: масив int[8]  (Capacity = 8)", fontsize=12.5, fontfamily="DejaVu Sans Mono")
ax.annotate("", xy=(62.4, 46), xytext=(40, 46), arrowprops=dict(arrowstyle="<->", lw=1.6, color="#16A34A"))
ax.text(51, 40, "зайнято: Count = 3", ha="center", fontsize=12, color="#15803D")
ax.annotate("", xy=(98, 46), xytext=(62.4, 46), arrowprops=dict(arrowstyle="<->", lw=1.6, color="#D97706"))
ax.text(80, 40, "запас: ще 5 елементів без нового масиву", ha="center", fontsize=12, color="#B45309")
ax.text(2, 18, "Count — скільки елементів у списку. Capacity — розмір внутрішнього масиву.\nКоли Count досягає Capacity, Add створює масив удвічі більший і копіює в нього елементи.",
        fontsize=12, color="#334155", linespacing=1.5)
save(fig, __file__)
