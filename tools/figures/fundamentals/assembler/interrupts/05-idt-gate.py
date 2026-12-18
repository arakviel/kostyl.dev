import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, RED, arrow, box, canvas, save

fig, ax = canvas(12.5, 4.4)
ax.text(50, 96, "Дескриптор шлюзу IDT у 64-розрядному режимі: 16 байтів", ha="center", fontsize=14, fontweight="bold")
fields = [("зміщення\nбіти 0-15", 2, BLUE, 13), ("селектор\nсегмента коду", 2, AMBER, 14), ("IST", 1, GREY, 7),
          ("тип, DPL,\nP", 1, GREEN, 11), ("зміщення\nбіти 16-31", 2, BLUE, 13), ("зміщення\nбіти 32-63", 4, BLUE, 22),
          ("резерв", 4, GREY, 12)]
x, offset = 3, 0
for text, size, color, width in fields:
    box(ax, x, 58, width - 0.8, 22, text, fc=color, size=11.5)
    ax.text(x + (width - 0.8) / 2, 52, f"{offset}" if size == 1 else f"{offset}-{offset + size - 1}", ha="center",
            va="center", fontsize=11, color="#475569")
    x += width + 0.6
    offset += size
ax.text(50, 43, "знизу під кожним полем - номери його байтів", fontsize=11, ha="center", color="#475569")

box(ax, 2, 8, 29, 24, "адреса обробника\n64 біти, зібрана\nз трьох частин", fc=BLUE, size=12)
box(ax, 35.5, 8, 29, 24, "DPL: з якого рівня\nпривілеїв дозволено\nвикликати через int", fc=GREEN, size=12)
box(ax, 69, 8, 29, 24, "тип: шлюз переривання\n(скидає IF) або\nшлюз пастки (не скидає)", fc=GREEN, size=12)
save(fig, __file__)
