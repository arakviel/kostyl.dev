"""Анотування 7 реальних скріншотів українського Statamic 6.45 Control Panel для Теми 7 (4x smooth)."""
from __future__ import annotations

import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[5]
sys.path.insert(0, str(ROOT / "tools" / "figures" / "cms"))

from _annotate import annotate_screenshot  # noqa: E402

RAW = ROOT / "tools" / "figures" / "cms" / "_raw" / "modern-cms" / "statamic-intro"
OUT = ROOT / "public" / "images" / "cms" / "modern-cms" / "statamic-intro"

SCALE = 2.0


def rect(x1: float, y1: float, x2: float, y2: float) -> tuple[float, float, float, float]:
    return (x1, y1, x2 - x1, y2 - y1)


def main() -> None:
    # 1. Login screen with Passkey
    annotate_screenshot(
        RAW / "01-cp-login.png",
        OUT / "control-panel-tour" / "01-cp-login.png",
        [
            {"num": 1, "box": rect(536, 336, 904, 514), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(536, 522, 904, 622), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(536, 678, 904, 738), "color": "violet", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 2. Dashboard + Ukrainian sidebar structure
    annotate_screenshot(
        RAW / "02-cp-dashboard.png",
        OUT / "control-panel-tour" / "02-cp-dashboard.png",
        [
            {"num": 1, "box": rect(8, 6, 1432, 52), "color": "blue", "badge": "bottom-right"},
            {"num": 2, "box": rect(12, 144, 184, 314), "color": "green", "badge": "right"},
            {"num": 3, "box": rect(12, 336, 184, 418), "color": "violet", "badge": "right"},
            {"num": 4, "box": rect(12, 438, 184, 576), "color": "amber", "badge": "right"},
            {"num": 5, "box": rect(12, 596, 184, 682), "color": "cyan", "badge": "right"},
            {"num": 6, "box": rect(586, 194, 1042, 854), "color": "red", "badge": "top-right"},
        ],
        coord_scale=SCALE,
    )

    # 3. Command Palette (Cmd+K)
    annotate_screenshot(
        RAW / "03-cp-command-palette.png",
        OUT / "control-panel-tour" / "03-cp-command-palette.png",
        [
            {"num": 1, "box": rect(332, 96, 1108, 158), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(332, 162, 1108, 516), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(332, 520, 1108, 566), "color": "amber", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 4. Utilities (Засоби)
    annotate_screenshot(
        RAW / "04-cp-utilities.png",
        OUT / "control-panel-tour" / "04-cp-utilities.png",
        [
            {"num": 1, "box": rect(12, 528, 184, 692), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(256, 184, 790, 366), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(810, 184, 1356, 366), "color": "amber", "badge": "top-right"},
            {"num": 4, "box": rect(256, 386, 790, 488), "color": "violet", "badge": "bottom-left"},
        ],
        coord_scale=SCALE,
    )

    # 5. Pages Collection Tree
    annotate_screenshot(
        RAW / "05-cp-pages-tree.png",
        OUT / "first-pages-and-globals" / "01-cp-pages-tree.png",
        [
            {"num": 1, "box": rect(1100, 92, 1390, 142), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(1134, 170, 1378, 210), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(242, 214, 1378, 260), "color": "amber", "badge": "left"},
            {"num": 4, "box": rect(242, 262, 1378, 434), "color": "violet", "badge": "left"},
            {"num": 5, "box": rect(242, 436, 1378, 528), "color": "cyan", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 6. Globals (site_settings)
    annotate_screenshot(
        RAW / "06-cp-globals-site-settings.png",
        OUT / "first-pages-and-globals" / "02-cp-globals-site-settings.png",
        [
            {"num": 1, "box": rect(12, 266, 184, 304), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(1174, 92, 1334, 142), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(312, 184, 1312, 482), "color": "amber", "badge": "top-left"},
            {"num": 4, "box": rect(312, 496, 1312, 654), "color": "violet", "badge": "bottom-left"},
        ],
        coord_scale=SCALE,
    )

    # 7. Navigation Tree (main_nav)
    annotate_screenshot(
        RAW / "07-cp-navigation-tree.png",
        OUT / "first-pages-and-globals" / "03-cp-navigation-tree.png",
        [
            {"num": 1, "box": rect(12, 186, 184, 268), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(1024, 92, 1332, 142), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(300, 166, 1324, 482), "color": "amber", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )


if __name__ == "__main__":
    main()
