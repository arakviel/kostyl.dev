import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, BLUE, GREEN, GREY, RED, box, canvas, save  # noqa: E402

fig, ax = canvas(12, 6.0)
ax.text(1, 97, "Дескриптор коду 0x00CF9A000000FFFF: вісім байтів", fontsize=14, fontweight="bold", va="center")

# байти у пам'яті: молодший байт першим (little-endian)
bytes_ = [("0", "FF", "limit 7:0", BLUE), ("1", "FF", "limit 15:8", BLUE), ("2", "00", "base 7:0", GREY), ("3", "00", "base 15:8", GREY),
          ("4", "00", "base 23:16", GREY), ("5", "9A", "access", AMBER), ("6", "CF", "flags | limit 19:16", GREEN), ("7", "00", "base 31:24", GREY)]
x = 3
for off, val, name, color in bytes_:
    box(ax, x, 62, 11, 17, val, fc=color, size=15, mono=True, weight="bold")
    ax.text(x + 5.5, 83, f"байт {off}", fontsize=10.5, ha="center")
    ax.text(x + 5.5, 57.5, name, fontsize=9.5, ha="center", va="center")
    x += 12

ax.text(3, 46, "access = 0x9A = 1001 1010", fontsize=12, fontweight="bold", va="center")
bits = [("1", "P", "сегмент\nприсутній"), ("00", "DPL", "кільце 0"), ("1", "S", "сегмент коду\nабо даних"), ("1", "E", "виконуваний"),
        ("0", "DC", "не підлеглий"), ("1", "R", "читання\nдозволене"), ("0", "A", "ще не\nвикористано")]
x = 3
for val, name, text in bits:
    w = 11 if len(val) == 1 else 15
    box(ax, x, 28, w, 11, val, fc=AMBER, size=12.5, mono=True)
    ax.text(x + w / 2, 25, name, fontsize=11, ha="center", fontweight="bold", va="center")
    ax.text(x + w / 2, 18, text, fontsize=9.3, ha="center", va="center")
    x += w + 2

ax.text(3, 6, "flags = 0xC: G = 1 (ліміт у сторінках по 4 КіБ), D = 1 (32-бітний сегмент).\nЛіміт 0xFFFFF сторінок дає 4 ГіБ. Дескриптор даних 0x00CF92000000FFFF відрізняється байтом access = 0x92.",
        fontsize=10.5, va="center")
save(fig, __file__)
