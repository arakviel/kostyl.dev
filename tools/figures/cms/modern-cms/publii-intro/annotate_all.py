"""Анотування всіх реальних скріншотів Publii 0.48.3 для Теми 2 (02.publii-intro).

Запуск:
    uv run --python 3.13 --with pillow python tools/figures/cms/modern-cms/publii-intro/annotate_all.py
"""
from __future__ import annotations

import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[5]  # kostyl.dev
sys.path.insert(0, str(ROOT / "tools" / "figures" / "cms"))

from _annotate import annotate_screenshot  # noqa: E402

RAW = ROOT / "tools" / "figures" / "cms" / "_raw" / "modern-cms" / "publii-intro"
OUT = ROOT / "public" / "images" / "cms" / "modern-cms" / "publii-intro"

# Вікно Publii на дисплеї 26: x=0, y=28, width=1356, height=820; зображення: 1440×870
WIN_X = 0.0
WIN_Y = 28.0
SCALE = 1440.0 / 1356.0  # 1.061947


def rect(x1: float, y1: float, x2: float, y2: float) -> tuple[float, float, float, float]:
    """Перетворює координати дисплея (x1, y1, x2, y2) у координати вікна (x, y, w, h)."""
    return (x1 - WIN_X, y1 - WIN_Y, x2 - x1, y2 - y1)


def main() -> None:
    # 1. Майстер створення першого сайту
    annotate_screenshot(
        RAW / "01-create-site-wizard.jpg",
        OUT / "installation-and-workspace" / "01-create-site-wizard.png",
        [
            {"num": 1, "box": rect(352, 218, 860, 263), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(352, 286, 990, 468), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(352, 484, 1004, 654), "color": "amber", "badge": "left"},
            {"num": 4, "box": rect(315, 678, 1041, 728), "color": "red", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 2. Головний інтерфейс (Dashboard / Posts)
    annotate_screenshot(
        RAW / "02-dashboard-posts.jpg",
        OUT / "installation-and-workspace" / "02-dashboard-posts.png",
        [
            {"num": 1, "box": rect(12, 68, 214, 110), "color": "blue", "badge": "top-right"},
            {"num": 2, "box": rect(12, 124, 214, 534), "color": "green", "badge": "bottom-right"},
            {"num": 3, "box": rect(258, 76, 548, 158), "color": "amber", "badge": "top-right"},
            {"num": 4, "box": rect(258, 174, 1315, 468), "color": "violet", "badge": "top-right"},
            {"num": 5, "box": rect(1148, 76, 1320, 122), "color": "red", "badge": "bottom-left"},
            {"num": 6, "box": rect(12, 726, 214, 770), "color": "cyan", "badge": "top-right"},
            {"num": 7, "box": rect(12, 776, 214, 822), "color": "blue", "badge": "bottom-right"},
        ],
        coord_scale=SCALE,
    )

    # 3. App Settings — Basic settings
    annotate_screenshot(
        RAW / "03a-app-settings-basic.jpg",
        OUT / "installation-and-workspace" / "03-app-settings-basic.png",
        [
            {"num": 1, "box": rect(936, 78, 1134, 122), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(240, 218, 1110, 398), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(240, 408, 1110, 555), "color": "amber", "badge": "left"},
            {"num": 4, "box": rect(240, 580, 1110, 828), "color": "violet", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 4. App Settings — Files location & Default list order
    annotate_screenshot(
        RAW / "03b-app-settings-files.jpg",
        OUT / "installation-and-workspace" / "04-app-settings-files.png",
        [
            {"num": 1, "box": rect(238, 146, 1114, 398), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(238, 474, 1114, 770), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(1312, 52, 1352, 100), "color": "amber", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 5. Tools -> Backups
    annotate_screenshot(
        RAW / "04-tools-backups.jpg",
        OUT / "project-structure-and-sqlite" / "01-tools-backups.png",
        [
            {"num": 1, "box": rect(1176, 76, 1320, 122), "color": "blue", "badge": "bottom-right"},
            {"num": 2, "box": rect(268, 174, 1135, 276), "color": "green", "badge": "bottom-left"},
            {"num": 3, "box": rect(1150, 222, 1304, 266), "color": "amber", "badge": "bottom-left"},
            {"num": 4, "box": rect(562, 84, 800, 126), "color": "cyan", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 6. Global Themes Manager
    annotate_screenshot(
        RAW / "05-themes-manager.jpg",
        OUT / "themes-and-customization" / "01-themes-manager.png",
        [
            {"num": 1, "box": rect(1002, 76, 1136, 122), "color": "blue", "badge": "bottom-right"},
            {"num": 2, "box": rect(224, 148, 512, 426), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(534, 148, 822, 426), "color": "amber", "badge": "top-left"},
            {"num": 4, "box": rect(766, 366, 806, 404), "color": "red", "badge": "bottom-right"},
        ],
        coord_scale=SCALE,
    )

    # 7. Site -> Theme Settings (Custom settings)
    annotate_screenshot(
        RAW / "06-theme-settings.jpg",
        OUT / "themes-and-customization" / "02-theme-settings.png",
        [
            {"num": 1, "box": rect(12, 326, 214, 370), "color": "blue", "badge": "top-right"},
            {"num": 2, "box": rect(358, 202, 514, 738), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(552, 202, 1226, 772), "color": "amber", "badge": "top-left"},
            {"num": 4, "box": rect(12, 724, 214, 822), "color": "cyan", "badge": "top-right"},
        ],
        coord_scale=SCALE,
    )

    # 8. Tools -> Custom CSS
    annotate_screenshot(
        RAW / "07-custom-css.jpg",
        OUT / "themes-and-customization" / "03-custom-css.png",
        [
            {"num": 1, "box": rect(914, 76, 1320, 122), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(260, 162, 1318, 476), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(258, 654, 550, 688), "color": "amber", "badge": "top-right"},
            {"num": 4, "box": rect(518, 84, 848, 126), "color": "cyan", "badge": "left"},
        ],
        coord_scale=SCALE,
    )


if __name__ == "__main__":
    main()
