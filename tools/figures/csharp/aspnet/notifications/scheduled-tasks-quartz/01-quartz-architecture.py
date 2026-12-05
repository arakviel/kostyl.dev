"""Архітектура Quartz.NET 4: Job + Trigger -> Scheduler -> SQLite JobStore -> QuartzHostedService."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import AMBER, BLUE, GREEN, GREY, arrow, box, canvas, save

fig, ax = canvas(13.2, 4.9)

# Зліва: постачальники подій
box(ax, 1, 68, 21, 22, "Minimal API Endpoint\nScheduleJob<T, TIn>()\nВідкладена задача", fc=BLUE, size=10.5)
box(ax, 1, 18, 21, 24, "Конфігурація старту\nq.ScheduleJob<Cleanup>()\nCron: щохвилини", fc=GREY, size=10.5)

# Центр: Trigger та JobDetail
box(ax, 32, 68, 22, 22, "ITrigger\nКоли запускати\n(Simple, Cron, Delay)", fc=AMBER, size=10.5)
box(ax, 32, 18, 22, 24, "IJobDetail / IJob<T>\nЩо виконувати\n+ JobData / Input JSON", fc=BLUE, size=10.5)

arrow(ax, 22.5, 79, 31.5, 79, "створює", size=9.5)
arrow(ax, 22.5, 30, 31.5, 30, "реєструє", size=9.5)

# Праворуч: SQLite JobStore
box(ax, 66, 48, 32, 32, "LocalTransactionJobStore\nSQLite (quartz.db)\nQRTZ_TRIGGERS, QRTZ_JOB_DETAILS\nQRTZ_EXECUTION_HISTORY", fc=AMBER, size=10, weight="bold")

arrow(ax, 54.5, 77, 65.5, 69)
ax.text(60, 77.5, "розклад", ha="center", va="bottom", fontsize=9.5)

arrow(ax, 54.5, 34, 65.5, 55)
ax.text(60.5, 42, "метадані", ha="center", va="center", fontsize=9.5,
        bbox=dict(fc="white", ec="none", pad=1.5))

# Низ: QuartzHostedService (ThreadPool -> DI -> Execute)
box(ax, 66, 6, 32, 24, "QuartzHostedService\nБере дозрілий тригер\nСтворює DI scope і викликає\nExecute(ctx, ct)", fc=GREEN, size=10)

arrow(ax, 82, 47.5, 82, 30.5)
ax.text(84, 39, "опитує та блокує", ha="left", va="center", fontsize=9.5)

save(fig, __file__)
