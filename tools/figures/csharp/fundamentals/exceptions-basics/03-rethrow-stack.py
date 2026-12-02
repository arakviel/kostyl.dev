"""throw; проти throw ex; (samples/csharp/fundamentals/17-exceptions/rethrow-stack.cs)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[3]))
from _style import AMBER, GREEN, GREY, RED, box, canvas, save  # noqa: E402

fig, ax = canvas(13, 4.6)
for x, title, frames, color, code in [
    (2, "throw;", ["Fail", "Outer", "Run"], GREEN, "catch (Exception ex)\n{\n    throw;\n}"),
    (52, "throw ex;", ["Outer", "Run"], RED, "catch (Exception ex)\n{\n    throw ex;\n}"),
]:
    ax.text(x + 23, 99, title, ha="center", fontsize=16, fontfamily="DejaVu Sans Mono", fontweight="bold")
    box(ax, x, 40, 22, 40, code, fc=GREY, mono=True, size=11.5, align="left")
    ax.text(x + 37, 87, "стек винятку у викликача", ha="center", fontsize=11.5, va="center")
    for i, name in enumerate(frames):
        box(ax, x + 27, 62 - i * 17, 20, 12, name, fc=color if i == 0 else GREY, mono=True, size=12.5)
ax.text(2, 6, "throw; зберігає місце, де кинуто виняток (є кадр Fail). throw ex; починає стек заново з поточного методу.",
        fontsize=11, color="#475569")
save(fig, __file__)
