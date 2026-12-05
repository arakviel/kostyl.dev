"""Конвеєр транскодування відео через Hangfire: аналіз -> паралельні якості -> фіналізація."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import AMBER, BLUE, GREEN, GREY, arrow, box, canvas, save

fig, ax = canvas(13.4, 4.9)

box(ax, 1, 38, 17, 24, "POST /videos/upload\nЗберігає .mp4\n202 Accepted", fc=GREY, size=10)
box(ax, 22, 38, 21, 24, "AnalyzeAndDispatch\nFFProbe.AnalyseAsync\nОбирає якості без\nапскейлу", fc=AMBER, size=10)

arrow(ax, 18.5, 50, 21.5, 50)

# Три паралельні якості
box(ax, 53, 70, 20, 18, "Transcode 360p\nFFMpegArguments\n800 kbps", fc=BLUE, size=10)
box(ax, 53, 41, 20, 18, "Transcode 480p\nFFMpegArguments\n1400 kbps", fc=BLUE, size=10)
box(ax, 53, 12, 20, 18, "Transcode 720p\nFFMpegArguments\n2500 kbps", fc=BLUE, size=10)

arrow(ax, 43.5, 56, 52.5, 79)
arrow(ax, 43.5, 50, 52.5, 50)
arrow(ax, 43.5, 44, 52.5, 21)
ax.text(48, 67, "Enqueue", ha="center", va="center", fontsize=9, bbox=dict(fc="white", ec="none", pad=1.5))

# Фіналізація
box(ax, 80, 34, 19, 32, "GenerateMaster\nPlaylistAsync\nперевірка .m3u8\nCompleted", fc=GREEN, size=9.5, weight="bold")

arrow(ax, 73.5, 79, 79.5, 58, ls="--")
arrow(ax, 73.5, 50, 79.5, 50, ls="--")
arrow(ax, 73.5, 21, 79.5, 42)
ax.text(76.5, 26, "Continue", ha="center", va="top", fontsize=9, bbox=dict(fc="white", ec="none", pad=1.5))

save(fig, __file__)
