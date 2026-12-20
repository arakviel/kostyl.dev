"""Анотування 3 скріншотів розділу Server у Publii 0.48.3 для Теми 4 (4x smooth)."""
from __future__ import annotations

import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[5]
sys.path.insert(0, str(ROOT / "tools" / "figures" / "cms"))

from _annotate import annotate_screenshot  # noqa: E402

RAW = ROOT / "tools" / "figures" / "cms" / "_raw" / "modern-cms" / "static-deployment"
OUT = ROOT / "public" / "images" / "cms" / "modern-cms" / "static-deployment"

WIN_X = 0.0
WIN_Y = 28.0
SCALE = 1440.0 / 1356.0


def rect(x1: float, y1: float, x2: float, y2: float) -> tuple[float, float, float, float]:
    return (x1 - WIN_X, y1 - WIN_Y, x2 - x1, y2 - y1)


def main() -> None:
    # 1. Екран Server — вибір протоколу (5 зон)
    annotate_screenshot(
        RAW / "01-server-protocols.jpg",
        OUT / "publii-sync-and-sftp" / "01-server-protocols.png",
        [
            {"num": 1, "box": rect(12, 448, 214, 492), "color": "blue", "badge": "top-right"},
            {"num": 2, "box": rect(336, 228, 938, 376), "color": "amber", "badge": "top-left"},
            {"num": 3, "box": rect(950, 228, 1244, 376), "color": "violet", "badge": "top-right"},
            {"num": 4, "box": rect(336, 390, 1244, 536), "color": "green", "badge": "top-left"},
            {"num": 5, "box": rect(336, 550, 1244, 696), "color": "cyan", "badge": "bottom-left"},
        ],
        coord_scale=SCALE,
    )

    # 2. Форма GitHub Pages (5 зон)
    annotate_screenshot(
        RAW / "02-server-github-pages.jpg",
        OUT / "publii-sync-and-sftp" / "02-server-github-pages.png",
        [
            {"num": 1, "box": rect(354, 72, 1226, 276), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(354, 290, 1226, 456), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(354, 468, 1226, 526), "color": "red", "badge": "left"},
            {"num": 4, "box": rect(354, 534, 1226, 720), "color": "amber", "badge": "left"},
            {"num": 5, "box": rect(1010, 770, 1252, 822), "color": "violet", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 3. Форма SFTP with SSH key (5 зон)
    annotate_screenshot(
        RAW / "03-server-sftp.jpg",
        OUT / "publii-sync-and-sftp" / "03-server-sftp.png",
        [
            {"num": 1, "box": rect(354, 82, 1226, 224), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(354, 236, 1226, 412), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(354, 424, 1226, 610), "color": "red", "badge": "left"},
            {"num": 4, "box": rect(354, 622, 1226, 742), "color": "amber", "badge": "left"},
            {"num": 5, "box": rect(1010, 768, 1252, 822), "color": "violet", "badge": "left"},
        ],
        coord_scale=SCALE,
    )


if __name__ == "__main__":
    main()
