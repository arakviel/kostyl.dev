"""Архітектура Hangfire: Client (Enqueue/Schedule) -> PostgreSQL Storage -> Hangfire Server (Queues)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import AMBER, BLUE, GREEN, GREY, arrow, box, canvas, save

fig, ax = canvas(13.2, 4.8)

# Ліворуч: Minimal API / IBackgroundJobClient
box(ax, 1, 56, 25, 28, "Minimal API Endpoint\nIBackgroundJobClient\nEnqueue / Schedule /\nContinueJobWith", fc=BLUE, size=10.5)
box(ax, 1, 14, 25, 24, "IRecurringJobManager\nAddOrUpdate()\nCron: 0 3 * * *", fc=GREY, size=10.5)

# Центр: PostgreSQL Storage
box(ax, 37, 26, 28, 46, "PostgreSQL Storage\nсхема hangfire.*\nhangfire.job\nhangfire.jobqueue\nhangfire.state\nhangfire.set (Scheduled)", fc=AMBER, size=10, weight="bold")

arrow(ax, 26.5, 70, 36.5, 60)
ax.text(31.5, 69.5, "JSON", ha="center", va="bottom", fontsize=9.5)

arrow(ax, 26.5, 26, 36.5, 38)
ax.text(31.5, 27.5, "розклад", ha="center", va="top", fontsize=9.5)

# Праворуч: Hangfire Server & Workers
box(ax, 74, 58, 25, 26, "Hangfire Server\nWorkerCount = N\nQueues: critical ->\ndefault -> low", fc=GREEN, size=10)
box(ax, 74, 14, 25, 26, "DI Scope (Scoped)\nINotificationJobService\nAppDbContext + SSE", fc=BLUE, size=10)

arrow(ax, 65.5, 62, 73.5, 70, "опитує", size=9.5)
arrow(ax, 86.5, 57.5, 86.5, 40.5)
ax.text(88.5, 49, "виконує", ha="left", va="center", fontsize=9.5)
arrow(ax, 73.5, 27, 65.5, 35)
ax.text(69.5, 26.5, "Succeeded /\nRetry", ha="center", va="top", fontsize=9.5)

save(fig, __file__)
