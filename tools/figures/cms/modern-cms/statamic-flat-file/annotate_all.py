"""Анотування 11 реальних скріншотів Statamic 6.45 (Flat-File, Stache, Revisions, Git, Forms, Search, Static Cache) для Теми 9."""
from __future__ import annotations

import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[5]
sys.path.insert(0, str(ROOT / "tools" / "figures" / "cms"))

from _annotate import annotate_screenshot  # noqa: E402

RAW = ROOT / "tools" / "figures" / "cms" / "_raw" / "modern-cms" / "statamic-flat-file"
OUT = ROOT / "public" / "images" / "cms" / "modern-cms" / "statamic-flat-file"

SCALE = 2.0


def rect(x1: float, y1: float, x2: float, y2: float) -> tuple[float, float, float, float]:
    return (x1, y1, x2 - x1, y2 - y1)


def main() -> None:
    # 1. Dated articles collection list
    annotate_screenshot(
        RAW / "01-cp-articles-dated-list.png",
        OUT / "yaml-markdown-storage" / "02-cp-articles-dated-list.png",
        [
            {"num": 1, "box": rect(12, 160, 184, 266), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(238, 200, 742, 252), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(240, 262, 1384, 476), "color": "amber", "badge": "top-left"},
            {"num": 4, "box": rect(1234, 92, 1388, 142), "color": "violet", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 2. Cache Manager (Stache metrics, Static Cache disabled)
    annotate_screenshot(
        RAW / "02-cp-cache-manager-stache.png",
        OUT / "stache-index-internals" / "02-cp-cache-manager-stache.png",
        [
            {"num": 1, "box": rect(240, 166, 1386, 338), "color": "blue", "badge": "top-left"},
            {"num": 2, "box": rect(240, 356, 1386, 494), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(240, 512, 1386, 650), "color": "amber", "badge": "top-left"},
            {"num": 4, "box": rect(240, 666, 1386, 728), "color": "violet", "badge": "top-left"},
            {"num": 5, "box": rect(1242, 94, 1388, 140), "color": "red", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 3. Revisions History slide-over drawer
    annotate_screenshot(
        RAW / "03-cp-revisions-history.png",
        OUT / "git-workflow-and-revisions" / "01-cp-revisions-history.png",
        [
            {"num": 1, "box": rect(166, 10, 356, 46), "color": "blue", "badge": "bottom"},
            {"num": 2, "box": rect(982, 8, 1434, 70), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(1004, 134, 1412, 190), "color": "amber", "badge": "left"},
            {"num": 4, "box": rect(1004, 200, 1412, 366), "color": "violet", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 4. Git Utility panel
    annotate_screenshot(
        RAW / "04-cp-utilities-git.png",
        OUT / "git-workflow-and-revisions" / "02-cp-utilities-git.png",
        [
            {"num": 1, "box": rect(12, 530, 184, 586), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(300, 168, 600, 290), "color": "green", "badge": "right"},
            {"num": 3, "box": rect(316, 294, 1308, 666), "color": "amber", "badge": "top-left"},
            {"num": 4, "box": rect(1176, 94, 1326, 142), "color": "violet", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 5. Form configuration (Honeypot & storage)
    annotate_screenshot(
        RAW / "05-cp-form-config.png",
        OUT / "forms-and-search" / "01-cp-form-config.png",
        [
            {"num": 1, "box": rect(494, 6, 1060, 52), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(240, 322, 1386, 566), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(240, 588, 1386, 750), "color": "amber", "badge": "top-left"},
            {"num": 4, "box": rect(240, 774, 1386, 864), "color": "violet", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )

    # 6. Form submissions table
    annotate_screenshot(
        RAW / "06-cp-form-submissions.png",
        OUT / "forms-and-search" / "02-cp-form-submissions.png",
        [
            {"num": 1, "box": rect(908, 94, 1326, 142), "color": "blue", "badge": "top-right"},
            {"num": 2, "box": rect(298, 206, 916, 256), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(298, 266, 1326, 650), "color": "amber", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )

    # 7. Form single submission detail
    annotate_screenshot(
        RAW / "06b-cp-form-submission-detail.png",
        OUT / "forms-and-search" / "03-cp-form-submission-detail.png",
        [
            {"num": 1, "box": rect(294, 94, 1334, 136), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(304, 166, 1322, 370), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(304, 384, 1322, 548), "color": "amber", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )

    # 8. Live enroll form
    annotate_screenshot(
        RAW / "07-live-enroll-form.png",
        OUT / "forms-and-search" / "04-live-enroll-form.png",
        [
            {"num": 1, "box": rect(174, 110, 750, 260), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(364, 326, 1076, 600), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(368, 614, 548, 662), "color": "amber", "badge": "right"},
        ],
        coord_scale=SCALE,
    )

    # 9. Search Utility panel
    annotate_screenshot(
        RAW / "08-cp-utilities-search.png",
        OUT / "forms-and-search" / "05-cp-utilities-search.png",
        [
            {"num": 1, "box": rect(12, 534, 184, 686), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(254, 280, 1372, 326), "color": "amber", "badge": "left"},
            {"num": 3, "box": rect(254, 336, 1372, 386), "color": "green", "badge": "left"},
            {"num": 4, "box": rect(1242, 94, 1388, 140), "color": "violet", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 10. Live search results page
    annotate_screenshot(
        RAW / "09-live-search-results.png",
        OUT / "forms-and-search" / "06-live-search-results.png",
        [
            {"num": 1, "box": rect(174, 110, 754, 260), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(178, 314, 1262, 434), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(178, 448, 1262, 714), "color": "amber", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )

    # 11. Cache Manager with Half-Measure Static Cache ACTIVE
    annotate_screenshot(
        RAW / "10-cp-cache-manager-static-active.png",
        OUT / "static-caching" / "03-cp-cache-manager-static-active.png",
        [
            {"num": 1, "box": rect(240, 166, 942, 336), "color": "blue", "badge": "top-left"},
            {"num": 2, "box": rect(936, 174, 1382, 214), "color": "green", "badge": "top-right"},
            {"num": 3, "box": rect(240, 354, 1386, 524), "color": "amber", "badge": "top-left"},
            {"num": 4, "box": rect(240, 540, 1386, 844), "color": "violet", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )


if __name__ == "__main__":
    main()
