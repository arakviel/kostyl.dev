"""Анотування 8 реальних скріншотів Adminer (PostgreSQL 16), Statamic 6 Hybrid CP та Laravel Debugbar для Теми 10."""
from __future__ import annotations

import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[5]
sys.path.insert(0, str(ROOT / "tools" / "figures" / "cms"))

from _annotate import annotate_screenshot  # noqa: E402

RAW = ROOT / "tools" / "figures" / "cms" / "_raw" / "modern-cms" / "statamic-database"
OUT = ROOT / "public" / "images" / "cms" / "modern-cms" / "statamic-database"

SCALE = 2.0


def rect(x1: float, y1: float, x2: float, y2: float) -> tuple[float, float, float, float]:
    return (x1, y1, x2 - x1, y2 - y1)


def main() -> None:
    # 1. Statamic CP Hybrid Cache Manager (Lecture 1)
    annotate_screenshot(
        RAW / "05-cp-hybrid-cache-manager.png",
        OUT / "when-flat-file-is-not-enough" / "02-cp-hybrid-cache-manager.png",
        [
            {"num": 1, "box": rect(240, 166, 1386, 338), "color": "blue", "badge": "top-left"},
            {"num": 2, "box": rect(240, 356, 1386, 494), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(240, 512, 1386, 650), "color": "amber", "badge": "top-left"},
            {"num": 4, "box": rect(6, 834, 1434, 868), "color": "violet", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )

    # 2. Adminer PostgreSQL tables overview (Lecture 2)
    annotate_screenshot(
        RAW / "01-adminer-tables-overview.png",
        OUT / "eloquent-driver-setup" / "02-adminer-tables-overview.png",
        [
            {"num": 1, "box": rect(10, 108, 336, 200), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(8, 250, 338, 846), "color": "green", "badge": "right"},
            {"num": 3, "box": rect(396, 330, 1192, 728), "color": "amber", "badge": "top-left"},
            {"num": 4, "box": rect(396, 224, 654, 298), "color": "violet", "badge": "right"},
        ],
        coord_scale=SCALE,
    )

    # 3. Adminer entries table schema (JSONB + Indexes) (Lecture 2)
    annotate_screenshot(
        RAW / "03-adminer-entries-schema.png",
        OUT / "eloquent-driver-setup" / "03-adminer-entries-schema.png",
        [
            {"num": 1, "box": rect(396, 174, 782, 482), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(396, 488, 782, 520), "color": "green", "badge": "right"},
            {"num": 3, "box": rect(396, 616, 608, 854), "color": "amber", "badge": "right"},
        ],
        coord_scale=SCALE,
    )

    # 4. Adminer entries table data (Lecture 2)
    annotate_screenshot(
        RAW / "02-adminer-entries-table.png",
        OUT / "eloquent-driver-setup" / "04-adminer-entries-table.png",
        [
            {"num": 1, "box": rect(400, 276, 756, 314), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(396, 360, 742, 766), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(744, 360, 1434, 766), "color": "amber", "badge": "top-left"},
            {"num": 4, "box": rect(400, 774, 524, 838), "color": "violet", "badge": "bottom"},
        ],
        coord_scale=SCALE,
    )

    # 5. Adminer form_submissions table (Lecture 2)
    annotate_screenshot(
        RAW / "04-adminer-form-submissions.png",
        OUT / "eloquent-driver-setup" / "05-adminer-form-submissions.png",
        [
            {"num": 1, "box": rect(8, 550, 336, 582), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(396, 360, 668, 492), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(670, 360, 1294, 492), "color": "amber", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )

    # 6. Statamic CP Courses served from PostgreSQL + Debugbar Queries badge (Lecture 2)
    annotate_screenshot(
        RAW / "06-cp-courses-from-postgres.png",
        OUT / "eloquent-driver-setup" / "06-cp-courses-from-postgres.png",
        [
            {"num": 1, "box": rect(238, 274, 1384, 498), "color": "blue", "badge": "top-left"},
            {"num": 2, "box": rect(260, 834, 434, 868), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(822, 834, 1318, 868), "color": "amber", "badge": "top-right"},
        ],
        coord_scale=SCALE,
    )

    # 7. Live /courses page with Laravel Debugbar SQL Queries (N+1 trace!) (Lecture 3)
    annotate_screenshot(
        RAW / "07-live-courses-debugbar-sql.png",
        OUT / "eloquent-queries-and-optimization" / "01-live-courses-debugbar-sql.png",
        [
            {"num": 1, "box": rect(176, 110, 1266, 526), "color": "blue", "badge": "top-left"},
            {"num": 2, "box": rect(348, 534, 520, 574), "color": "red", "badge": "top-left"},
            {"num": 3, "box": rect(6, 622, 1434, 672), "color": "green", "badge": "top-right"},
            {"num": 4, "box": rect(6, 674, 1434, 864), "color": "amber", "badge": "top-right"},
        ],
        coord_scale=SCALE,
    )

    # 8. Adminer EXPLAIN ANALYZE hitting idx_entries_data_gin (Lecture 3)
    annotate_screenshot(
        RAW / "08-adminer-jsonb-explain.png",
        OUT / "eloquent-queries-and-optimization" / "03-adminer-jsonb-explain.png",
        [
            {"num": 1, "box": rect(404, 144, 1140, 236), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(398, 256, 1196, 408), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(398, 412, 1196, 480), "color": "amber", "badge": "left"},
            {"num": 4, "box": rect(398, 482, 1196, 536), "color": "violet", "badge": "left"},
        ],
        coord_scale=SCALE,
    )


if __name__ == "__main__":
    main()
