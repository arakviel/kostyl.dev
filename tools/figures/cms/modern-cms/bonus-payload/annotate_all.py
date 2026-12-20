"""Анотування 9 реальних скріншотів Payload CMS 3.97.0 + Next.js 16.5.3 (українська адмінка) для Бонусної теми 3 (15.bonus-payload)."""
from __future__ import annotations

import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[5]
sys.path.insert(0, str(ROOT / "tools" / "figures" / "cms"))

from _annotate import annotate_screenshot  # noqa: E402

RAW = ROOT / "tools" / "figures" / "cms" / "_raw" / "modern-cms" / "bonus-payload"
OUT = ROOT / "public" / "images" / "cms" / "modern-cms" / "bonus-payload"

SCALE = 2.0


def rect(x1: float, y1: float, x2: float, y2: float) -> tuple[float, float, float, float]:
    return (x1, y1, x2 - x1, y2 - y1)


def main() -> None:
    # 1. Admin Dashboard (Lecture 1)
    annotate_screenshot(
        RAW / "01-payload-admin-dashboard.png",
        OUT / "code-first-inside-nextjs" / "02-payload-admin-dashboard.png",
        [
            {"num": 1, "box": rect(14, 12, 184, 44), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(60, 66, 1052, 200), "color": "green", "badge": "top-right"},
            {"num": 3, "box": rect(60, 218, 720, 352), "color": "amber", "badge": "right"},
            {"num": 4, "box": rect(60, 370, 390, 504), "color": "violet", "badge": "right"},
            {"num": 5, "box": rect(1344, 10, 1390, 48), "color": "red", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 2. Courses Collection List (Lecture 2)
    annotate_screenshot(
        RAW / "02-payload-courses-list.png",
        OUT / "collections-fields-and-lexical" / "02-payload-courses-list.png",
        [
            {"num": 1, "box": rect(56, 56, 250, 98), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(58, 114, 1380, 158), "color": "green", "badge": "top-right"},
            {"num": 3, "box": rect(58, 192, 1380, 486), "color": "amber", "badge": "bottom-left"},
            {"num": 4, "box": rect(1176, 504, 1384, 536), "color": "violet", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 3. Course Editor: Lexical + Inline Blocks + Sidebar (Lecture 2)
    annotate_screenshot(
        RAW / "03-payload-editor-lexical-blocks.png",
        OUT / "collections-fields-and-lexical" / "03-payload-editor-lexical-blocks.png",
        [
            {"num": 1, "box": rect(48, 8, 1388, 52), "color": "blue", "badge": "bottom-left"},
            {"num": 2, "box": rect(58, 62, 902, 126), "color": "green", "badge": "right"},
            {"num": 3, "box": rect(62, 184, 902, 646), "color": "amber", "badge": "top-right"},
            {"num": 4, "box": rect(62, 656, 902, 862), "color": "violet", "badge": "top-right"},
            {"num": 5, "box": rect(986, 84, 1386, 782), "color": "red", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )

    # 4. Course Editor: Layout Blocks Tab (Lecture 2)
    annotate_screenshot(
        RAW / "04-payload-editor-layout-blocks.png",
        OUT / "collections-fields-and-lexical" / "04-payload-editor-layout-blocks.png",
        [
            {"num": 1, "box": rect(56, 194, 456, 240), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(58, 286, 900, 862), "color": "green", "badge": "top-right"},
            {"num": 3, "box": rect(988, 554, 1384, 672), "color": "amber", "badge": "left"},
            {"num": 4, "box": rect(988, 684, 1384, 780), "color": "violet", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 5. Versions Timeline (Lecture 3)
    annotate_screenshot(
        RAW / "05-payload-versions-list.png",
        OUT / "access-control-hooks-and-versions" / "02-payload-versions-list.png",
        [
            {"num": 1, "box": rect(1124, 62, 1384, 102), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(58, 194, 1380, 244), "color": "green", "badge": "bottom-right"},
            {"num": 3, "box": rect(58, 248, 1380, 294), "color": "amber", "badge": "left"},
            {"num": 4, "box": rect(58, 298, 1380, 344), "color": "violet", "badge": "bottom-left"},
        ],
        coord_scale=SCALE,
    )

    # 6. Versions Side-by-Side Diff (Lecture 3)
    annotate_screenshot(
        RAW / "06-payload-versions-diff.png",
        OUT / "access-control-hooks-and-versions" / "03-payload-versions-diff.png",
        [
            {"num": 1, "box": rect(1208, 142, 1388, 174), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(56, 204, 712, 274), "color": "amber", "badge": "top-left"},
            {"num": 3, "box": rect(724, 204, 1384, 274), "color": "green", "badge": "top-right"},
            {"num": 4, "box": rect(56, 304, 1384, 858), "color": "red", "badge": "top-right"},
        ],
        coord_scale=SCALE,
    )

    # 7. Live Preview Split-Screen (Lecture 4)
    annotate_screenshot(
        RAW / "07-payload-live-preview.png",
        OUT / "local-api-live-preview-and-plugins" / "01-payload-live-preview.png",
        [
            {"num": 1, "box": rect(1106, 10, 1148, 48), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(58, 60, 502, 858), "color": "green", "badge": "top-right"},
            {"num": 3, "box": rect(844, 62, 1168, 92), "color": "amber", "badge": "left"},
            {"num": 4, "box": rect(578, 100, 1426, 858), "color": "violet", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )

    # 8. MCP API Key Permissions (Lecture 4)
    annotate_screenshot(
        RAW / "08-payload-mcp-api-key.png",
        OUT / "local-api-live-preview-and-plugins" / "02-payload-mcp-api-key.png",
        [
            {"num": 1, "box": rect(58, 246, 916, 434), "color": "blue", "badge": "top-right"},
            {"num": 2, "box": rect(58, 456, 916, 786), "color": "green", "badge": "top-right"},
            {"num": 3, "box": rect(996, 246, 1386, 626), "color": "amber", "badge": "top-left"},
            {"num": 4, "box": rect(996, 658, 1386, 832), "color": "violet", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )

    # 9. Next.js 16 Frontend Catalog via Local API (Lecture 4)
    annotate_screenshot(
        RAW / "09-nextjs-frontend-catalog.png",
        OUT / "local-api-live-preview-and-plugins" / "03-nextjs-frontend-catalog.png",
        [
            {"num": 1, "box": rect(10, 6, 1430, 58), "color": "blue", "badge": "bottom-left"},
            {"num": 2, "box": rect(10, 62, 1430, 104), "color": "green", "badge": "bottom-right"},
            {"num": 3, "box": rect(196, 232, 1244, 754), "color": "amber", "badge": "top-right"},
            {"num": 4, "box": rect(904, 692, 1236, 746), "color": "red", "badge": "bottom-right"},
        ],
        coord_scale=SCALE,
    )


if __name__ == "__main__":
    main()
