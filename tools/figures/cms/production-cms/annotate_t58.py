"""Анотація 12 реальних скріншотів для Тем 4–8 (Payload 3.97, Next.js 16.5, Adminer PG16).

Запуск:
    uv run --python 3.13 --with pillow python3 tools/figures/cms/production-cms/annotate_t58.py
"""
from __future__ import annotations

import sys
from pathlib import Path

ROOT = Path("/Users/arakviel/Work/kostyl.dev")
sys.path.insert(0, str(ROOT / "tools/figures/cms"))
from _annotate import annotate_screenshot  # noqa: E402

RAW = ROOT / "tools/figures/cms/_raw/production-cms"
OUT = ROOT / "public/images/cms/production-cms"


def main() -> None:
    jobs: list[tuple[str, list[dict], float]] = [
        # Theme 4: Ukrainian i18n Login + Custom 404 shell
        (
            "installation-hosting-and-env/04-payload-ukrainian-login.png",
            [
                {"box": (590, 272, 260, 48), "num": 1, "color": "blue", "badge": "top-right"},
                {"box": (476, 362, 488, 154), "num": 2, "color": "green", "badge": "right"},
                {"box": (476, 518, 118, 22), "num": 3, "color": "amber", "badge": "left"},
                {"box": (476, 558, 488, 44), "num": 4, "color": "violet", "badge": "right"},
            ],
            2.0,
        ),
        (
            "installation-hosting-and-env/03-nextjs-custom-404-page.png",
            [
                {"box": (14, 14, 1412, 102), "num": 1, "color": "blue", "badge": "bottom-left"},
                {"box": (554, 520, 330, 56), "num": 2, "color": "red", "badge": "right"},
            ],
            2.0,
        ),
        # Theme 5: Globals, Taxonomies, Media Crop & Focal Point
        (
            "content-modeling-and-lifecycle/01-payload-global-site-settings.png",
            [
                {"box": (48, 56, 376, 52), "num": 1, "color": "blue", "badge": "right"},
                {"box": (1216, 62, 168, 40), "num": 2, "color": "violet", "badge": "left"},
                {"box": (1292, 134, 92, 36), "num": 3, "color": "amber", "badge": "left"},
                {"box": (48, 206, 1344, 472), "num": 4, "color": "green", "badge": "top-right"},
            ],
            2.0,
        ),
        (
            "content-modeling-and-lifecycle/02-payload-categories-list.png",
            [
                {"box": (48, 56, 232, 48), "num": 1, "color": "blue", "badge": "right"},
                {"box": (48, 118, 1344, 48), "num": 2, "color": "amber", "badge": "top-right"},
                {"box": (48, 180, 1344, 182), "num": 3, "color": "green", "badge": "bottom-right"},
            ],
            2.0,
        ),
        (
            "content-modeling-and-lifecycle/03-payload-media-focal-point.png",
            [
                {"box": (1262, 134, 122, 36), "num": 1, "color": "blue", "badge": "left"},
                {"box": (52, 208, 1336, 122), "num": 2, "color": "violet", "badge": "top-right"},
                {"box": (216, 282, 396, 36), "num": 3, "color": "green", "badge": "right"},
                {"box": (52, 344, 1336, 152), "num": 4, "color": "amber", "badge": "top-right"},
            ],
            2.0,
        ),
        (
            "content-modeling-and-lifecycle/04-payload-media-edit-focal-modal.png",
            [
                {"box": (114, 126, 822, 464), "num": 1, "color": "blue", "badge": "top-left"},
                {"box": (964, 148, 424, 168), "num": 2, "color": "green", "badge": "top-left"},
                {"box": (964, 396, 424, 178), "num": 3, "color": "amber", "badge": "top-left"},
                {"box": (1116, 34, 268, 42), "num": 4, "color": "violet", "badge": "left"},
            ],
            2.0,
        ),
        # Theme 6: Frontend Course Detail Desktop & Mobile 390px
        (
            "design-ui-and-preview/01-nextjs-course-detail-desktop.png",
            [
                {"box": (354, 42, 732, 250), "num": 1, "color": "blue", "badge": "top-right"},
                {"box": (354, 306, 624, 48), "num": 2, "color": "cyan", "badge": "right"},
                {"box": (354, 612, 732, 108), "num": 3, "color": "green", "badge": "right"},
                {"box": (354, 782, 732, 114), "num": 4, "color": "violet", "badge": "right"},
            ],
            2.0,
        ),
        (
            "design-ui-and-preview/02-nextjs-mobile-390.png",
            [
                {"box": (16, 14, 358, 72), "num": 1, "color": "blue", "badge": "bottom-left"},
                {"box": (16, 94, 358, 54), "num": 2, "color": "cyan", "badge": "bottom-right"},
                {"box": (16, 344, 358, 476), "num": 3, "color": "green", "badge": "top-left"},
            ],
            2.0,
        ),
        # Theme 7: RBAC Users List & Role/Unlock Protection
        (
            "cms-security-and-backups/01-payload-users-rbac-list.png",
            [
                {"box": (48, 56, 286, 48), "num": 1, "color": "blue", "badge": "right"},
                {"box": (48, 178, 1344, 142), "num": 2, "color": "green", "badge": "bottom-right"},
            ],
            2.0,
        ),
        (
            "cms-security-and-backups/02-payload-user-edit-role.png",
            [
                {"box": (90, 224, 1260, 84), "num": 1, "color": "blue", "badge": "top-right"},
                {"box": (90, 318, 344, 42), "num": 2, "color": "red", "badge": "right"},
                {"box": (52, 514, 1336, 78), "num": 3, "color": "amber", "badge": "top-right"},
            ],
            2.0,
        ),
        # Theme 8: SEO Plugin SERP Validation & PG16 EXPLAIN ANALYZE
        (
            "performance-caching-and-seo/01-payload-seo-tab-serp.png",
            [
                {"box": (42, 138, 860, 124), "num": 1, "color": "red", "badge": "right"},
                {"box": (42, 276, 860, 132), "num": 2, "color": "green", "badge": "right"},
                {"box": (42, 418, 860, 132), "num": 3, "color": "blue", "badge": "right"},
                {"box": (42, 608, 722, 210), "num": 4, "color": "violet", "badge": "right"},
            ],
            2.0,
        ),
        (
            "performance-caching-and-seo/02-adminer-pg16-explain-esr.png",
            [
                {"box": (294, 118, 560, 102), "num": 1, "color": "blue", "badge": "right"},
                {"box": (296, 224, 1022, 132), "num": 2, "color": "green", "badge": "top-right"},
                {"box": (296, 396, 260, 48), "num": 3, "color": "amber", "badge": "right"},
            ],
            2.0,
        ),
    ]

    for rel, anns, scale in jobs:
        out_path = annotate_screenshot(RAW / rel, OUT / rel, anns, coord_scale=scale)
        print(f"Annotated -> {out_path.relative_to(ROOT)}")


if __name__ == "__main__":
    main()
