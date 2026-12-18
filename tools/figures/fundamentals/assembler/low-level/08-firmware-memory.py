import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, RED, arrow, box, canvas, save  # noqa: E402

fig, ax = canvas(12, 5.6)
ax.text(1, 96, "Flash (енергонезалежна)", fontsize=13.5, fontweight="bold", va="center")
box(ax, 1, 72, 36, 16, "0x0000: вектори\nrjmp reset, rjmp timer1_tick", fc=AMBER, size=11.5)
box(ax, 1, 50, 36, 16, "0x0068: data_init\n03 20  (початкові значення)", fc=BLUE, size=11.5, mono=False)
box(ax, 1, 28, 36, 16, "reset, головний цикл,\nобробник", fc=GREY, size=11.5)

ax.text(63, 96, "SRAM (зникає без живлення)", fontsize=13.5, fontweight="bold", va="center")
box(ax, 63, 62, 36, 26, "0x0100: .data\nperiod = 3, led_mask = 0x20", fc=BLUE, size=11.5)
box(ax, 63, 30, 36, 26, "0x0102: .bss\nticks, tick_flag, blinks,\nreset_cause (нулі)", fc=GREEN, size=11.5)
box(ax, 63, 6, 36, 18, "стек росте вниз\nвід RAMEND (0x08FF)", fc=GREY, size=11.5)

arrow(ax, 38, 58, 62, 75, color="#2563EB", lw=2)
ax.text(52, 83, "copy_data: lpm, st", fontsize=11.5, ha="center", color="#2563EB", va="center")
arrow(ax, 38, 40, 62, 43, color="#16A34A", lw=2)
ax.text(50, 33, "clear_bss: st r1 (нуль)", fontsize=11.5, ha="center", color="#16A34A", va="center")
ax.text(1, 12, "startup-код виконується один раз\nпісля скидання, до головного циклу.", fontsize=11.5, va="center")
save(fig, __file__)
