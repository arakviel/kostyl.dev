"""Анотування 7 реальних скріншотів Statamic 6.45 (Blueprints, Assets, Bard, Replicator, Antlers) для Теми 8."""
from __future__ import annotations

import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[5]
sys.path.insert(0, str(ROOT / "tools" / "figures" / "cms"))

from _annotate import annotate_screenshot  # noqa: E402

RAW = ROOT / "tools" / "figures" / "cms" / "_raw" / "modern-cms" / "statamic-blueprints-templates"
OUT = ROOT / "public" / "images" / "cms" / "modern-cms" / "statamic-blueprints-templates"

SCALE = 2.0


def rect(x1: float, y1: float, x2: float, y2: float) -> tuple[float, float, float, float]:
    return (x1, y1, x2 - x1, y2 - y1)


def main() -> None:
    # 1. Collection configuration (Courses)
    annotate_screenshot(
        RAW / "01-collection-courses-config.png",
        OUT / "collections-taxonomies-assets" / "01-collection-courses-config.png",
        [
            {"num": 1, "box": rect(12, 166, 184, 266), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(242, 164, 1384, 376), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(242, 404, 1384, 554), "color": "amber", "badge": "top-left"},
            {"num": 4, "box": rect(242, 584, 1384, 796), "color": "violet", "badge": "top-left"},
            {"num": 5, "box": rect(1274, 92, 1390, 142), "color": "cyan", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 2. Assets Focal Point Editor
    annotate_screenshot(
        RAW / "02-assets-focal-point.png",
        OUT / "collections-taxonomies-assets" / "02-assets-focal-point.png",
        [
            {"num": 1, "box": rect(38, 146, 390, 348), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(38, 370, 390, 456), "color": "amber", "badge": "right"},
            {"num": 3, "box": rect(38, 458, 390, 514), "color": "green", "badge": "right"},
            {"num": 4, "box": rect(958, 578, 1430, 862), "color": "violet", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )

    # 3. Blueprint Builder (Courses -> Курс)
    annotate_screenshot(
        RAW / "03-blueprint-builder.png",
        OUT / "blueprints-and-fieldsets" / "01-blueprint-builder.png",
        [
            {"num": 1, "box": rect(12, 344, 184, 384), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(300, 164, 1326, 376), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(300, 410, 1326, 452), "color": "violet", "badge": "left"},
            {"num": 4, "box": rect(300, 466, 1326, 718), "color": "amber", "badge": "top-left"},
            {"num": 5, "box": rect(300, 720, 668, 768), "color": "cyan", "badge": "bottom-left"},
            {"num": 6, "box": rect(1222, 92, 1330, 142), "color": "red", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 4. Fieldsets -> SEO та Open Graph
    annotate_screenshot(
        RAW / "04-fieldsets-seo.png",
        OUT / "blueprints-and-fieldsets" / "02-fieldsets-seo.png",
        [
            {"num": 1, "box": rect(12, 374, 184, 414), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(300, 164, 1326, 352), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(300, 384, 1326, 586), "color": "amber", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )

    # 5. Bard Editor with Callout & Code Block Sets
    annotate_screenshot(
        RAW / "05-bard-editor-sets.png",
        OUT / "bard-and-replicator" / "01-bard-editor-sets.png",
        [
            {"num": 1, "box": rect(240, 158, 530, 196), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(260, 266, 1006, 314), "color": "green", "badge": "top-right"},
            {"num": 3, "box": rect(268, 390, 996, 624), "color": "amber", "badge": "left"},
            {"num": 4, "box": rect(268, 686, 996, 864), "color": "violet", "badge": "left"},
            {"num": 5, "box": rect(1058, 210, 1390, 506), "color": "cyan", "badge": "top-right"},
        ],
        coord_scale=SCALE,
    )

    # 6. Replicator Page Builder on Home page
    annotate_screenshot(
        RAW / "06-replicator-landing.png",
        OUT / "bard-and-replicator" / "02-replicator-landing.png",
        [
            {"num": 1, "box": rect(240, 158, 494, 196), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(262, 330, 1012, 372), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(262, 382, 1012, 720), "color": "amber", "badge": "left"},
            {"num": 4, "box": rect(262, 738, 1012, 864), "color": "violet", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 7. Live rendered Antlers catalog (/courses)
    annotate_screenshot(
        RAW / "07-live-courses-antlers.png",
        OUT / "antlers-templating" / "01-live-courses-antlers.png",
        [
            {"num": 1, "box": rect(166, 10, 1272, 62), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(166, 106, 690, 244), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(178, 294, 536, 484), "color": "amber", "badge": "top-left"},
            {"num": 4, "box": rect(548, 294, 1260, 720), "color": "violet", "badge": "top-right"},
            {"num": 5, "box": rect(166, 774, 1272, 824), "color": "cyan", "badge": "left"},
        ],
        coord_scale=SCALE,
    )


if __name__ == "__main__":
    main()
