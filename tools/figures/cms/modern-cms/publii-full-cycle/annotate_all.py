"""Анотування всіх 11 скріншотів Publii 0.48.3 для Теми 3 (03.publii-full-cycle) з 4x-антиаліасингом.

Запуск:
    uv run --python 3.13 --with pillow python3 tools/figures/cms/modern-cms/publii-full-cycle/annotate_all.py
"""
from __future__ import annotations

import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[5]
sys.path.insert(0, str(ROOT / "tools" / "figures" / "cms"))

from _annotate import annotate_screenshot  # noqa: E402

RAW = ROOT / "tools" / "figures" / "cms" / "_raw" / "modern-cms" / "publii-full-cycle"
OUT = ROOT / "public" / "images" / "cms" / "modern-cms" / "publii-full-cycle"

WIN_X = 0.0
WIN_Y = 28.0
SCALE = 1440.0 / 1356.0  # 1.061947


def rect(x1: float, y1: float, x2: float, y2: float) -> tuple[float, float, float, float]:
    return (x1 - WIN_X, y1 - WIN_Y, x2 - x1, y2 - y1)


def main() -> None:
    # 01.content-editors.md
    # 1. Вибір редактора при першому пості
    annotate_screenshot(
        RAW / "00-choose-editor.jpg",
        OUT / "content-editors" / "01-choose-editor.png",
        [
            {"num": 1, "box": rect(455, 298, 1124, 396), "color": "amber", "badge": "left"},
            {"num": 2, "box": rect(455, 398, 1124, 492), "color": "blue", "badge": "left"},
            {"num": 3, "box": rect(455, 494, 1124, 590), "color": "green", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 2. Block Editor (6 зон)
    annotate_screenshot(
        RAW / "01-block-editor.jpg",
        OUT / "content-editors" / "02-block-editor.png",
        [
            {"num": 1, "box": rect(12, 68, 212, 110), "color": "blue", "badge": "bottom-left"},
            {"num": 2, "box": rect(295, 130, 1065, 182), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(330, 198, 1020, 422), "color": "amber", "badge": "left"},
            {"num": 4, "box": rect(330, 586, 1020, 676), "color": "violet", "badge": "left"},
            {"num": 5, "box": rect(1148, 76, 1344, 120), "color": "red", "badge": "left"},
            {"num": 6, "box": rect(14, 798, 125, 842), "color": "cyan", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )

    # 3. Markdown Editor (4 зони)
    annotate_screenshot(
        RAW / "02-markdown-editor.jpg",
        OUT / "content-editors" / "03-markdown-editor.png",
        [
            {"num": 1, "box": rect(12, 68, 212, 110), "color": "blue", "badge": "bottom-left"},
            {"num": 2, "box": rect(185, 132, 1165, 215), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(330, 232, 1020, 772), "color": "amber", "badge": "left"},
            {"num": 4, "box": rect(1148, 76, 1344, 120), "color": "red", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 02.posts-pages-tags-authors.md
    # 4. Бічна панель Post Settings (6 зон)
    annotate_screenshot(
        RAW / "04-post-settings-sidebar.jpg",
        OUT / "posts-pages-tags-authors" / "01-post-settings-sidebar.png",
        [
            {"num": 1, "box": rect(958, 146, 1336, 326), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(958, 336, 1336, 456), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(958, 480, 1336, 534), "color": "amber", "badge": "left"},
            {"num": 4, "box": rect(958, 538, 1336, 586), "color": "violet", "badge": "left"},
            {"num": 5, "box": rect(958, 590, 1336, 636), "color": "red", "badge": "left"},
            {"num": 6, "box": rect(958, 640, 1336, 690), "color": "cyan", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 5. Екран Pages (4 зони)
    annotate_screenshot(
        RAW / "05-pages-screen.jpg",
        OUT / "posts-pages-tags-authors" / "02-pages-screen.png",
        [
            {"num": 1, "box": rect(12, 166, 214, 208), "color": "blue", "badge": "top-right"},
            {"num": 2, "box": rect(1146, 76, 1320, 122), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(1200, 128, 1320, 158), "color": "amber", "badge": "left"},
            {"num": 4, "box": rect(260, 174, 1315, 405), "color": "violet", "badge": "bottom-left"},
        ],
        coord_scale=SCALE,
    )

    # 6. Екран Tags + Edit Tag drawer (4 зони)
    annotate_screenshot(
        RAW / "06-tags-edit.jpg",
        OUT / "posts-pages-tags-authors" / "03-tags-edit.png",
        [
            {"num": 1, "box": rect(260, 174, 926, 386), "color": "blue", "badge": "bottom-left"},
            {"num": 2, "box": rect(958, 172, 1334, 598), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(958, 610, 1334, 650), "color": "amber", "badge": "left"},
            {"num": 4, "box": rect(958, 680, 1334, 830), "color": "violet", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 7. Екран Authors + Edit Author drawer (3 зони)
    annotate_screenshot(
        RAW / "07-authors-edit.jpg",
        OUT / "posts-pages-tags-authors" / "04-authors-edit.png",
        [
            {"num": 1, "box": rect(260, 174, 926, 274), "color": "blue", "badge": "bottom-left"},
            {"num": 2, "box": rect(958, 172, 1334, 598), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(958, 608, 1334, 830), "color": "amber", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 03.media-and-responsive-images.md
    # 8. Site Settings -> Website Speed / Responsive Images / WebP & AVIF (4 зони)
    annotate_screenshot(
        RAW / "10-site-settings-speed-avif.jpg",
        OUT / "media-and-responsive-images" / "01-website-speed-avif.png",
        [
            {"num": 1, "box": rect(358, 355, 514, 398), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(552, 140, 1218, 456), "color": "green", "badge": "top-right"},
            {"num": 3, "box": rect(552, 502, 1218, 692), "color": "amber", "badge": "top-right"},
            {"num": 4, "box": rect(552, 728, 1218, 840), "color": "red", "badge": "top-right"},
        ],
        coord_scale=SCALE,
    )

    # 04.menus-and-site-settings.md
    # 9. Menus із вкладеним деревом (5 зон)
    annotate_screenshot(
        RAW / "08-menus-tree.jpg",
        OUT / "menus-and-site-settings" / "01-menus-tree.png",
        [
            {"num": 1, "box": rect(1176, 76, 1320, 122), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(266, 222, 1304, 266), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(312, 326, 1302, 566), "color": "amber", "badge": "left"},
            {"num": 4, "box": rect(312, 568, 1302, 750), "color": "violet", "badge": "left"},
            {"num": 5, "box": rect(266, 774, 1304, 818), "color": "cyan", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )

    # 10. Site Settings -> Basic settings (4 зони)
    annotate_screenshot(
        RAW / "09-site-settings-basic.jpg",
        OUT / "menus-and-site-settings" / "02-site-settings-basic.png",
        [
            {"num": 1, "box": rect(958, 76, 1246, 122), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(356, 398, 1226, 536), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(356, 546, 1226, 646), "color": "amber", "badge": "left"},
            {"num": 4, "box": rect(356, 652, 1226, 706), "color": "violet", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 11. Site Settings -> URLs (3 зони)
    annotate_screenshot(
        RAW / "09b-site-settings-urls.jpg",
        OUT / "menus-and-site-settings" / "03-site-settings-urls.png",
        [
            {"num": 1, "box": rect(358, 182, 514, 224), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(552, 136, 1218, 345), "color": "green", "badge": "top-right"},
            {"num": 3, "box": rect(552, 358, 1218, 795), "color": "amber", "badge": "top-right"},
        ],
        coord_scale=SCALE,
    )

    # 05.seo-plugins-and-local-preview.md
    # 12. Site Settings -> SEO (4 зони)
    annotate_screenshot(
        RAW / "11-site-settings-seo.jpg",
        OUT / "seo-plugins-and-local-preview" / "01-site-settings-seo.png",
        [
            {"num": 1, "box": rect(358, 146, 514, 360), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(552, 138, 1218, 212), "color": "red", "badge": "top-right"},
            {"num": 3, "box": rect(552, 218, 1218, 536), "color": "amber", "badge": "top-right"},
            {"num": 4, "box": rect(552, 604, 1218, 830), "color": "green", "badge": "top-right"},
        ],
        coord_scale=SCALE,
    )

    # 13. Live generated preview site (2880x1800 = 2x Chrome screenshot!)
    annotate_screenshot(
        RAW / "12-generated-site-preview.png",
        OUT / "seo-plugins-and-local-preview" / "02-generated-site-preview.png",
        [
            {"num": 1, "box": (60, 18, 1320, 74), "color": "blue", "badge": "bottom-left"},
            {"num": 2, "box": (65, 138, 1310, 290), "color": "green", "badge": "top-left"},
            {"num": 3, "box": (225, 490, 990, 385), "color": "amber", "badge": "left"},
        ],
        coord_scale=2.0,
    )


if __name__ == "__main__":
    main()
