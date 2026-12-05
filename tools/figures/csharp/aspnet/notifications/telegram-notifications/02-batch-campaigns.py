"""Розбиття масової розсилки на ізольовані батчі з TokenBucketRateLimiter та SemaphoreSlim."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import AMBER, BLUE, GREEN, GREY, arrow, box, canvas, save

fig, ax = canvas(13.2, 4.9)

box(ax, 1, 38, 22, 24, "CampaignOrchestrator\nStartCampaignAsync(id)\nchatIds.Chunk(BatchSize)", fc=AMBER, size=10, weight="bold")

box(ax, 30, 70, 21, 18, "CampaignBatch #1\nчерга \"campaigns\"\nSendBatchAsync(1)", fc=BLUE, size=9.5)
box(ax, 30, 41, 21, 18, "CampaignBatch #2\nчерга \"campaigns\"\nSendBatchAsync(2)", fc=BLUE, size=9.5)
box(ax, 30, 12, 21, 18, "CampaignBatch #N\nчерга \"campaigns\"\nSendBatchAsync(N)", fc=BLUE, size=9.5)

arrow(ax, 23.5, 56, 29.5, 79)
arrow(ax, 23.5, 50, 29.5, 50)
arrow(ax, 23.5, 44, 29.5, 21)

box(ax, 58, 34, 22, 32, "Обмеження всередині батчу\nTokenBucketRateLimiter\n(25 запитів / 1 с)\n+ SemaphoreSlim", fc=GREEN, size=9.5)

arrow(ax, 51.5, 79, 57.5, 56)
arrow(ax, 51.5, 50, 57.5, 50)
arrow(ax, 51.5, 21, 57.5, 44)

box(ax, 85, 38, 14, 24, "Telegram\nBot API\n< 30/с", fc=GREY, size=10)
arrow(ax, 80.5, 50, 84.5, 50)

save(fig, __file__)
