"""Анотування 10 реальних скріншотів Statamic 6.45 (Tags/Modifiers, Addon, Widget, RBAC, Live Preview, Multi-Site) для Теми 11."""
from __future__ import annotations

import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[5]
sys.path.insert(0, str(ROOT / "tools" / "figures" / "cms"))

from _annotate import annotate_screenshot  # noqa: E402

RAW = ROOT / "tools" / "figures" / "cms" / "_raw" / "modern-cms" / "statamic-backend-addons"
OUT = ROOT / "public" / "images" / "cms" / "modern-cms" / "statamic-backend-addons"

SCALE = 2.0


def rect(x1: float, y1: float, x2: float, y2: float) -> tuple[float, float, float, float]:
    return (x1, y1, x2 - x1, y2 - y1)


def main() -> None:
    # 1. Live Ukrainian course with custom Tag + Modifier + Locale switcher (Lecture 1)
    annotate_screenshot(
        RAW / "01-live-course-custom-tag-modifier.png",
        OUT / "custom-tags-modifiers-scopes" / "02-live-course-custom-tag-modifier.png",
        [
            {"num": 1, "box": rect(178, 108, 594, 148), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(178, 266, 622, 304), "color": "green", "badge": "right"},
            {"num": 3, "box": rect(1038, 14, 1134, 54), "color": "amber", "badge": "left"},
            {"num": 4, "box": rect(320, 384, 1120, 774), "color": "violet", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )

    # 2. Installed Addons in Statamic CP (Lecture 3)
    annotate_screenshot(
        RAW / "02-cp-addons-installed.png",
        OUT / "building-addons" / "02-cp-addons-installed.png",
        [
            {"num": 1, "box": rect(12, 502, 184, 538), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(310, 212, 1316, 256), "color": "amber", "badge": "top-left"},
            {"num": 3, "box": rect(310, 262, 1316, 304), "color": "green", "badge": "bottom-left"},
            {"num": 4, "box": rect(1106, 94, 1326, 142), "color": "violet", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 3. Custom Dashboard Widget from local Addon (Lecture 3)
    annotate_screenshot(
        RAW / "03-cp-dashboard-custom-widget.png",
        OUT / "building-addons" / "03-cp-dashboard-custom-widget.png",
        [
            {"num": 1, "box": rect(238, 168, 1386, 330), "color": "blue", "badge": "top-left"},
            {"num": 2, "box": rect(238, 344, 804, 570), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(820, 344, 1386, 570), "color": "amber", "badge": "top-right"},
        ],
        coord_scale=SCALE,
    )

    # 4. Users list (Lecture 4)
    annotate_screenshot(
        RAW / "04-cp-users-list.png",
        OUT / "rbac-and-permissions" / "02-cp-users-list.png",
        [
            {"num": 1, "box": rect(12, 690, 184, 816), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(240, 306, 1384, 366), "color": "amber", "badge": "top-left"},
            {"num": 3, "box": rect(240, 368, 1384, 424), "color": "green", "badge": "bottom-left"},
            {"num": 4, "box": rect(1020, 94, 1386, 142), "color": "violet", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 5. Role permissions matrix (Lecture 4)
    annotate_screenshot(
        RAW / "05-cp-role-permissions-matrix.png",
        OUT / "rbac-and-permissions" / "03-cp-role-permissions-matrix.png",
        [
            {"num": 1, "box": rect(12, 766, 184, 854), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(298, 166, 1326, 404), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(298, 408, 1326, 512), "color": "red", "badge": "left"},
            {"num": 4, "box": rect(298, 540, 1326, 836), "color": "amber", "badge": "top-left"},
            {"num": 5, "box": rect(1092, 94, 1326, 142), "color": "violet", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 6. User Groups list (Lecture 4)
    annotate_screenshot(
        RAW / "06-cp-groups-editorial.png",
        OUT / "rbac-and-permissions" / "04-cp-groups-editorial.png",
        [
            {"num": 1, "box": rect(12, 738, 184, 822), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(240, 240, 1384, 368), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(930, 94, 1386, 142), "color": "violet", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 7. Live Preview split-screen (Lecture 5)
    annotate_screenshot(
        RAW / "07-cp-live-preview-split.png",
        OUT / "live-preview-and-multisite" / "01-cp-live-preview-split.png",
        [
            {"num": 1, "box": rect(12, 126, 376, 860), "color": "blue", "badge": "top-right"},
            {"num": 2, "box": rect(406, 62, 1424, 860), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(966, 8, 1418, 48), "color": "amber", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 8. Multi-Site sites configuration (/cp/sites) (Lecture 5)
    annotate_screenshot(
        RAW / "08-cp-multisite-sites-config.png",
        OUT / "live-preview-and-multisite" / "02-cp-multisite-sites-config.png",
        [
            {"num": 1, "box": rect(12, 608, 184, 646), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(260, 266, 1364, 330), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(260, 332, 1364, 396), "color": "amber", "badge": "bottom-left"},
            {"num": 4, "box": rect(1002, 10, 1172, 46), "color": "violet", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 9. Multi-Site entry editor with origin/active switcher & synced fields (Lecture 5)
    annotate_screenshot(
        RAW / "09-cp-multisite-entry-switcher.png",
        OUT / "live-preview-and-multisite" / "03-cp-multisite-entry-switcher.png",
        [
            {"num": 1, "box": rect(260, 272, 1018, 536), "color": "blue", "badge": "top-left"},
            {"num": 2, "box": rect(260, 548, 1018, 766), "color": "amber", "badge": "bottom-left"},
            {"num": 3, "box": rect(1062, 504, 1388, 666), "color": "green", "badge": "left"},
            {"num": 4, "box": rect(1062, 212, 1388, 312), "color": "violet", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 10. Live English localized course page (/en/courses/modern-cms) (Lecture 5)
    annotate_screenshot(
        RAW / "10-live-multisite-en-course.png",
        OUT / "live-preview-and-multisite" / "04-live-multisite-en-course.png",
        [
            {"num": 1, "box": rect(1038, 14, 1134, 54), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(178, 108, 920, 304), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(320, 384, 1120, 668), "color": "amber", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )


if __name__ == "__main__":
    main()
