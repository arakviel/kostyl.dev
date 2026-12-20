"""Анотування 8 реальних скріншотів Keystatic 0.6.10 + Astro 7.5.2 для Бонусної теми 4 (16.bonus-keystatic-astro)."""
from __future__ import annotations

import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[5]
sys.path.insert(0, str(ROOT / "tools" / "figures" / "cms"))

from _annotate import annotate_screenshot  # noqa: E402

RAW = ROOT / "tools" / "figures" / "cms" / "_raw" / "modern-cms" / "bonus-keystatic-astro"
OUT = ROOT / "public" / "images" / "cms" / "modern-cms" / "bonus-keystatic-astro"

SCALE = 2.0


def rect(x1: float, y1: float, x2: float, y2: float) -> tuple[float, float, float, float]:
    return (x1, y1, x2 - x1, y2 - y1)


def main() -> None:
    # 1. Keystatic Dashboard (Lecture 2)
    annotate_screenshot(
        RAW / "01-keystatic-dashboard.png",
        OUT / "keystatic-schema-and-ui" / "02-keystatic-dashboard.png",
        [
            {"num": 1, "box": rect(8, 12, 248, 52), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(8, 84, 248, 330), "color": "green", "badge": "bottom-right"},
            {"num": 3, "box": rect(292, 92, 1036, 186), "color": "amber", "badge": "top-right"},
            {"num": 4, "box": rect(292, 210, 658, 304), "color": "violet", "badge": "right"},
        ],
        coord_scale=SCALE,
    )

    # 2. Keystatic Guides Collection List (Lecture 2)
    annotate_screenshot(
        RAW / "02-keystatic-guides-list.png",
        OUT / "keystatic-schema-and-ui" / "03-keystatic-guides-list.png",
        [
            {"num": 1, "box": rect(288, 16, 430, 50), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(1136, 12, 1412, 52), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(286, 86, 1414, 122), "color": "amber", "badge": "top-right"},
            {"num": 4, "box": rect(286, 126, 1414, 344), "color": "violet", "badge": "bottom-left"},
        ],
        coord_scale=SCALE,
    )

    # 3. Keystatic Guide Editor Top Fields (Lecture 2)
    annotate_screenshot(
        RAW / "03-keystatic-markdoc-editor-top.png",
        OUT / "keystatic-schema-and-ui" / "04-keystatic-markdoc-editor-top.png",
        [
            {"num": 1, "box": rect(288, 16, 668, 48), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(1142, 12, 1412, 52), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(288, 88, 1176, 256), "color": "amber", "badge": "top-right"},
            {"num": 4, "box": rect(288, 386, 1176, 818), "color": "violet", "badge": "top-right"},
        ],
        coord_scale=SCALE,
    )

    # 4. Keystatic Markdoc Editor with Custom Callout Component (Lecture 2)
    annotate_screenshot(
        RAW / "04-keystatic-markdoc-components.png",
        OUT / "keystatic-schema-and-ui" / "05-keystatic-markdoc-components.png",
        [
            {"num": 1, "box": rect(292, 68, 1172, 316), "color": "blue", "badge": "top-right"},
            {"num": 2, "box": rect(294, 362, 1170, 412), "color": "green", "badge": "top-right"},
            {"num": 3, "box": rect(1100, 366, 1160, 404), "color": "red", "badge": "right"},
            {"num": 4, "box": rect(304, 608, 1162, 732), "color": "amber", "badge": "top-right"},
        ],
        coord_scale=SCALE,
    )

    # 5. Keystatic Singleton Settings (Lecture 2)
    annotate_screenshot(
        RAW / "05-keystatic-singleton-settings.png",
        OUT / "keystatic-schema-and-ui" / "06-keystatic-singleton-settings.png",
        [
            {"num": 1, "box": rect(8, 286, 248, 326), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(288, 90, 1176, 512), "color": "green", "badge": "top-right"},
            {"num": 3, "box": rect(1222, 12, 1412, 52), "color": "amber", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 6. Astro 7 Home Page with Islands (Lecture 3)
    annotate_screenshot(
        RAW / "06-astro-home-islands.png",
        OUT / "astro-content-collections" / "02-astro-home-islands.png",
        [
            {"num": 1, "box": rect(14, 10, 1424, 54), "color": "blue", "badge": "bottom-left"},
            {"num": 2, "box": rect(14, 60, 1424, 102), "color": "green", "badge": "bottom-right"},
            {"num": 3, "box": rect(212, 248, 1228, 316), "color": "amber", "badge": "top-right"},
            {"num": 4, "box": rect(212, 334, 1228, 858), "color": "violet", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )

    # 7. Astro 7 Guide Article Page — 0 KB Client JS (Lecture 3)
    annotate_screenshot(
        RAW / "07-astro-guide-zero-js.png",
        OUT / "astro-content-collections" / "03-astro-guide-zero-js.png",
        [
            {"num": 1, "box": rect(332, 178, 1108, 418), "color": "blue", "badge": "top-right"},
            {"num": 2, "box": rect(458, 200, 566, 232), "color": "green", "badge": "top"},
            {"num": 3, "box": rect(332, 434, 1108, 708), "color": "amber", "badge": "top-right"},
            {"num": 4, "box": rect(362, 720, 1078, 854), "color": "violet", "badge": "top-right"},
        ],
        coord_scale=SCALE,
    )

    # 8. Astro 7 Active React Island Filter (Lecture 3)
    annotate_screenshot(
        RAW / "08-astro-search-island-active.png",
        OUT / "astro-content-collections" / "04-astro-search-island-active.png",
        [
            {"num": 1, "box": rect(826, 260, 1016, 302), "color": "blue", "badge": "top"},
            {"num": 2, "box": rect(212, 334, 1228, 592), "color": "green", "badge": "top-right"},
            {"num": 3, "box": rect(14, 650, 1424, 702), "color": "amber", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )


if __name__ == "__main__":
    main()
