"""Структура адаптивного HLS-потоку: master.m3u8 -> variant playlists -> .ts сегменти."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import AMBER, BLUE, GREEN, GREY, arrow, box, canvas, save

fig, ax = canvas(13.2, 4.6)

# Верхній рівень: плеєр + master.m3u8
box(ax, 2, 62, 23, 22, "Відеоплеєр (hls.js)\nОбирає якість під\nшвидкість мережі", fc=BLUE, size=10.5)
box(ax, 38, 62, 27, 22, "master.m3u8\n#EXT-X-STREAM-INF\nBANDWIDTH + RESOLUTION", fc=AMBER, size=10.5, weight="bold")

arrow(ax, 25.5, 73, 37.5, 73, "запит", size=9.5)

# Варіанти плейлистів + сегменти
box(ax, 4, 12, 26, 26, "360p/playlist_360p.m3u8\n800 kbps (640x360)\n360p_000.ts, 360p_001.ts...", fc=GREY, size=9.5)
box(ax, 37, 12, 27, 26, "480p/playlist_480p.m3u8\n1400 kbps (854x480)\n480p_000.ts, 480p_001.ts...", fc=BLUE, size=9.5)
box(ax, 70, 12, 27, 26, "720p/playlist_720p.m3u8\n2500 kbps (1280x720)\n720p_000.ts, 720p_001.ts...", fc=GREEN, size=9.5)

arrow(ax, 44, 61.5, 17, 38.5)
arrow(ax, 51, 61.5, 50.5, 38.5)
arrow(ax, 58, 61.5, 83, 38.5)

save(fig, __file__)
