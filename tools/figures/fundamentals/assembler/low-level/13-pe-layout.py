import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, RED, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(12, 5.2)
ax.text(1, 96, "Файл hello.efi (8192 байти): заголовки та код", fontsize=14, fontweight="bold", va="center")
cells = [(1, 12, "DOS-заголовок\n'MZ' і зсув\n0x00 – 0x3F", GREY), (14, 14, "Підпис 'PE'\nі COFF-заголовок\n0x40 – 0x57", BLUE),
         (29, 22, "Додатковий заголовок\nSubsystem = 10 (EFI)\nвхід, база, вирівнювання", AMBER), (52, 12, "Таблиця\nсекцій\n(.text)", GREEN),
         (65, 12, "Нулі до\n0x1000", GREY), (78, 21, "Код з 0x1000\nentry: ConOut->\nOutputString", RED)]
for x, w, t, c in cells:
    box(ax, x, 50, w, 30, t, fc=c, size=10.5)
ax.plot([0.5, 77], [44, 44], color="#1E293B", lw=1.4)
ax.text(38, 39, "заголовки: перша сторінка файлу (SizeOfHeaders = 0x1000)", ha="center", fontsize=11.5)
ax.plot([78, 99.5], [44, 44], color="#1E293B", lw=1.4)
ax.text(89, 39, "секція .text", ha="center", fontsize=11.5)
ax.text(1, 22, "Прошивка читає файл, перевіряє підпис та Machine = 0x8664, бачить Subsystem = 10\n"
        "і викликає точку входу з двома аргументами: "
        "ідентифікатором образу й адресою таблиці системи (угода Microsoft x64: RCX, RDX).", fontsize=11.5, va="center")
save(fig, __file__)
