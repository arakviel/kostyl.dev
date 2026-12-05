"""Асинхронний конвеєр конвертації зображень у WebP через Hangfire та ImageSharp."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import AMBER, BLUE, GREEN, GREY, arrow, box, canvas, save

fig, ax = canvas(13.2, 4.8)

# Верхній потік: HTTP Upload -> 202 Accepted
box(ax, 1, 64, 21, 22, "POST /images/upload\nmultipart/form-data\nвалідація + ліміт 50 МБ", fc=BLUE, size=10)
box(ax, 29, 64, 21, 22, "Диск (wwwroot/images)\noriginal/{guid}.jpg\n+ запис у PostgreSQL", fc=GREY, size=10)
box(ax, 57, 64, 19, 22, "Hangfire Queue\nimage-processing\nEnqueue(job.Id)", fc=AMBER, size=10, weight="bold")
box(ax, 82, 64, 17, 22, "202 Accepted\njobId + statusUrl\nклієнт не чекає", fc=GREEN, size=10)

arrow(ax, 22.5, 75, 28.5, 75)
arrow(ax, 50.5, 75, 56.5, 75)
arrow(ax, 76.5, 75, 81.5, 75)

# Нижній потік: Worker -> ImageSharp -> Status Completed
box(ax, 57, 14, 21, 24, "Hangfire Worker\nImageConversionService\nStatus = Processing", fc=BLUE, size=10)
box(ax, 29, 14, 22, 24, "ImageSharp 4.1\nResizeIfNeeded(4096)\nWebpEncoder (Quality=85)", fc=AMBER, size=10)
box(ax, 1, 14, 21, 24, "Результат\nwebp/{guid}.webp\nStatus = Completed", fc=GREEN, size=10)

arrow(ax, 67, 63.5, 67, 38.5)
ax.text(69, 51, "бере задачу", ha="left", va="center", fontsize=9.5)
arrow(ax, 56.5, 26, 51.5, 26)
arrow(ax, 28.5, 26, 22.5, 26)

# Полінг клієнта справа
box(ax, 82, 14, 17, 24, "GET /images/1/status\nIMonitoringApi +\ncompressionPercent", fc=GREY, size=9.5)
arrow(ax, 90.5, 63.5, 90.5, 38.5)
ax.text(91.5, 51, "опитування", ha="left", va="center", fontsize=9.5)

save(fig, __file__)
