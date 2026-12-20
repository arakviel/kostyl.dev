"""Анотування 9 реальних скріншотів Directus 12.7.0 (українська Data Studio) для Бонусної теми 1 (13.bonus-directus)."""
from __future__ import annotations

import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[5]
sys.path.insert(0, str(ROOT / "tools" / "figures" / "cms"))

from _annotate import annotate_screenshot  # noqa: E402

RAW = ROOT / "tools" / "figures" / "cms" / "_raw" / "modern-cms" / "bonus-directus"
OUT = ROOT / "public" / "images" / "cms" / "modern-cms" / "bonus-directus"

SCALE = 2.0


def rect(x1: float, y1: float, x2: float, y2: float) -> tuple[float, float, float, float]:
    return (x1, y1, x2 - x1, y2 - y1)


def main() -> None:
    # 1. Data Studio: Content -> Events Table (Lecture 1)
    annotate_screenshot(
        RAW / "01-directus-content-events.png",
        OUT / "data-first-architecture" / "02-directus-content-events.png",
        [
            {"num": 1, "box": rect(4, 58, 52, 434), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(60, 58, 272, 166), "color": "green", "badge": "bottom-right"},
            {"num": 3, "box": rect(326, 94, 1094, 326), "color": "amber", "badge": "top-left"},
            {"num": 4, "box": rect(1090, 8, 1396, 50), "color": "red", "badge": "left"},
            {"num": 5, "box": rect(1118, 60, 1430, 274), "color": "violet", "badge": "bottom-left"},
            {"num": 6, "box": rect(1118, 824, 1430, 864), "color": "cyan", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )

    # 2. Insights Dashboard (Lecture 1)
    annotate_screenshot(
        RAW / "02-directus-insights-dashboard.png",
        OUT / "data-first-architecture" / "03-directus-insights-dashboard.png",
        [
            {"num": 1, "box": rect(60, 62, 272, 152), "color": "blue", "badge": "bottom-right"},
            {"num": 2, "box": rect(326, 58, 1068, 184), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(326, 188, 1068, 386), "color": "amber", "badge": "bottom-left"},
            {"num": 4, "box": rect(1184, 8, 1396, 50), "color": "violet", "badge": "bottom-left"},
        ],
        coord_scale=SCALE,
    )

    # 3. Data Model Overview (Lecture 2)
    annotate_screenshot(
        RAW / "03-directus-data-model.png",
        OUT / "data-model-and-relations" / "02-directus-data-model.png",
        [
            {"num": 1, "box": rect(60, 62, 272, 632), "color": "blue", "badge": "top-right"},
            {"num": 2, "box": rect(326, 98, 1060, 292), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(326, 314, 502, 344), "color": "amber", "badge": "right"},
            {"num": 4, "box": rect(1118, 8, 1430, 100), "color": "violet", "badge": "bottom-left"},
        ],
        coord_scale=SCALE,
    )

    # 4. Data Model -> events Fields & Relations (Lecture 2)
    annotate_screenshot(
        RAW / "04-directus-data-model-events-fields.png",
        OUT / "data-model-and-relations" / "03-directus-data-model-events-fields.png",
        [
            {"num": 1, "box": rect(326, 98, 1046, 192), "color": "blue", "badge": "top-right"},
            {"num": 2, "box": rect(326, 198, 1046, 444), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(326, 448, 686, 502), "color": "amber", "badge": "right"},
            {"num": 4, "box": rect(326, 756, 1046, 812), "color": "violet", "badge": "top-left"},
            {"num": 5, "box": rect(326, 834, 1046, 866), "color": "red", "badge": "top-right"},
        ],
        coord_scale=SCALE,
    )

    # 5. Event Editor Form (Lecture 2)
    annotate_screenshot(
        RAW / "05-directus-event-editor-form.png",
        OUT / "data-model-and-relations" / "04-directus-event-editor-form.png",
        [
            {"num": 1, "box": rect(326, 98, 1034, 224), "color": "blue", "badge": "top-left"},
            {"num": 2, "box": rect(326, 234, 1034, 472), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(688, 492, 1034, 676), "color": "amber", "badge": "top-right"},
            {"num": 4, "box": rect(326, 704, 670, 794), "color": "violet", "badge": "right"},
            {"num": 5, "box": rect(1118, 62, 1430, 222), "color": "red", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )

    # 6. Access Policy Granular CRUD Matrix (Lecture 3)
    annotate_screenshot(
        RAW / "06-directus-access-policy.png",
        OUT / "access-control-and-flows" / "01-directus-access-policy.png",
        [
            {"num": 1, "box": rect(60, 114, 272, 184), "color": "blue", "badge": "top-right"},
            {"num": 2, "box": rect(326, 98, 1034, 304), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(326, 362, 1034, 570), "color": "amber", "badge": "top-right"},
            {"num": 4, "box": rect(326, 576, 1034, 844), "color": "violet", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )

    # 7. Visual Automation Flow Graph (Lecture 3)
    annotate_screenshot(
        RAW / "07-directus-flows-visual-graph.png",
        OUT / "access-control-and-flows" / "02-directus-flows-visual-graph.png",
        [
            {"num": 1, "box": rect(320, 92, 588, 362), "color": "blue", "badge": "top-left"},
            {"num": 2, "box": rect(648, 98, 908, 358), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(974, 98, 1232, 358), "color": "amber", "badge": "top-left"},
            {"num": 4, "box": rect(974, 390, 1232, 646), "color": "red", "badge": "top-left"},
            {"num": 5, "box": rect(1170, 8, 1390, 48), "color": "violet", "badge": "bottom-left"},
        ],
        coord_scale=SCALE,
    )

    # 8. File Library & On-the-fly Transforms (Lecture 4)
    annotate_screenshot(
        RAW / "08-directus-file-library.png",
        OUT / "api-sdk-and-realtime" / "01-directus-file-library.png",
        [
            {"num": 1, "box": rect(60, 62, 272, 224), "color": "blue", "badge": "bottom-right"},
            {"num": 2, "box": rect(320, 146, 814, 356), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(1034, 8, 1388, 50), "color": "amber", "badge": "bottom-left"},
        ],
        coord_scale=SCALE,
    )

    # 9. Directus 12 Native AI Assistant & LLM Settings (Lecture 4)
    annotate_screenshot(
        RAW / "09-directus-settings-ai-mcp.png",
        OUT / "api-sdk-and-realtime" / "02-directus-settings-ai-mcp.png",
        [
            {"num": 1, "box": rect(60, 364, 272, 404), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(326, 98, 1046, 256), "color": "green", "badge": "top-right"},
            {"num": 3, "box": rect(326, 286, 1046, 846), "color": "amber", "badge": "top-right"},
        ],
        coord_scale=SCALE,
    )


if __name__ == "__main__":
    main()
