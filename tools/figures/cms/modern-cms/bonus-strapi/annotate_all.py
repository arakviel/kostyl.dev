"""Анотування 8 реальних скріншотів Strapi 5.67.0 (українська адмін-панель) для Бонусної теми 2 (14.bonus-strapi)."""
from __future__ import annotations

import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[5]
sys.path.insert(0, str(ROOT / "tools" / "figures" / "cms"))

from _annotate import annotate_screenshot  # noqa: E402

RAW = ROOT / "tools" / "figures" / "cms" / "_raw" / "modern-cms" / "bonus-strapi"
OUT = ROOT / "public" / "images" / "cms" / "modern-cms" / "bonus-strapi"

SCALE = 2.0


def rect(x1: float, y1: float, x2: float, y2: float) -> tuple[float, float, float, float]:
    return (x1, y1, x2 - x1, y2 - y1)


def main() -> None:
    # 1. Admin Home Dashboard (Lecture 1)
    annotate_screenshot(
        RAW / "01-strapi-admin-home.png",
        OUT / "strapi-architecture-and-setup" / "02-strapi-admin-home.png",
        [
            {"num": 1, "box": rect(4, 58, 48, 434), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(108, 34, 420, 120), "color": "green", "badge": "right"},
            {"num": 3, "box": rect(1254, 42, 1388, 84), "color": "amber", "badge": "left"},
            {"num": 4, "box": rect(110, 524, 742, 856), "color": "violet", "badge": "top-left"},
            {"num": 5, "box": rect(756, 524, 1388, 856), "color": "red", "badge": "top-right"},
        ],
        coord_scale=SCALE,
    )

    # 2. Content-Type Builder -> Article with Blocks + Dynamic Zone (Lecture 2)
    annotate_screenshot(
        RAW / "02-strapi-ctb-article-dynamic-zone.png",
        OUT / "content-type-builder-and-dynamic-zones" / "01-strapi-ctb-article-dynamic-zone.png",
        [
            {"num": 1, "box": rect(64, 182, 272, 760), "color": "blue", "badge": "top-right"},
            {"num": 2, "box": rect(340, 382, 1384, 444), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(340, 452, 1384, 856), "color": "amber", "badge": "top-right"},
            {"num": 4, "box": rect(858, 42, 1386, 82), "color": "violet", "badge": "bottom-left"},
        ],
        coord_scale=SCALE,
    )

    # 3. Content Manager -> Articles List with i18n locale (Lecture 2)
    annotate_screenshot(
        RAW / "03-strapi-content-manager-articles.png",
        OUT / "content-type-builder-and-dynamic-zones" / "02-strapi-content-manager-articles.png",
        [
            {"num": 1, "box": rect(64, 122, 272, 396), "color": "blue", "badge": "bottom-right"},
            {"num": 2, "box": rect(1188, 164, 1386, 208), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(340, 218, 1386, 474), "color": "amber", "badge": "top-left"},
            {"num": 4, "box": rect(1238, 56, 1386, 98), "color": "red", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 4. Article Editor: Draft/Published Tabs + Blocks Editor + i18n (Lecture 2)
    annotate_screenshot(
        RAW / "04-strapi-article-editor-blocks-dz.png",
        OUT / "content-type-builder-and-dynamic-zones" / "03-strapi-article-editor-blocks-dz.png",
        [
            {"num": 1, "box": rect(338, 140, 568, 240), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(1118, 48, 1386, 92), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(358, 534, 1104, 862), "color": "amber", "badge": "top-right"},
            {"num": 4, "box": rect(1134, 274, 1386, 514), "color": "violet", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )

    # 5. Article Editor: Expanded Dynamic Zone Components (Lecture 2)
    annotate_screenshot(
        RAW / "05-strapi-article-dynamic-zone-open.png",
        OUT / "content-type-builder-and-dynamic-zones" / "04-strapi-article-dynamic-zone-open.png",
        [
            {"num": 1, "box": rect(656, 352, 804, 392), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(340, 408, 1122, 788), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(340, 802, 1122, 856), "color": "amber", "badge": "top-right"},
        ],
        coord_scale=SCALE,
    )

    # 6. Revamped Media Library (Lecture 2)
    annotate_screenshot(
        RAW / "06-strapi-media-library.png",
        OUT / "content-type-builder-and-dynamic-zones" / "05-strapi-media-library.png",
        [
            {"num": 1, "box": rect(64, 110, 272, 232), "color": "blue", "badge": "bottom-right"},
            {"num": 2, "box": rect(340, 186, 1124, 404), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(1152, 68, 1386, 174), "color": "amber", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 7. Settings -> API Tokens (Lecture 3)
    annotate_screenshot(
        RAW / "07-strapi-api-tokens.png",
        OUT / "api-permissions-and-populate" / "01-strapi-api-tokens.png",
        [
            {"num": 1, "box": rect(64, 68, 272, 424), "color": "blue", "badge": "top-right"},
            {"num": 2, "box": rect(340, 152, 1386, 348), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(1164, 40, 1386, 82), "color": "red", "badge": "left"},
            {"num": 4, "box": rect(64, 754, 272, 856), "color": "violet", "badge": "right"},
        ],
        coord_scale=SCALE,
    )

    # 8. Settings -> Users & Permissions -> Public Role (Lecture 3)
    annotate_screenshot(
        RAW / "08-strapi-users-permissions-public.png",
        OUT / "api-permissions-and-populate" / "02-strapi-users-permissions-public.png",
        [
            {"num": 1, "box": rect(340, 170, 1386, 376), "color": "blue", "badge": "top-right"},
            {"num": 2, "box": rect(404, 486, 916, 776), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(948, 392, 1352, 856), "color": "amber", "badge": "top-right"},
            {"num": 4, "box": rect(1264, 60, 1386, 98), "color": "red", "badge": "left"},
        ],
        coord_scale=SCALE,
    )


if __name__ == "__main__":
    main()
