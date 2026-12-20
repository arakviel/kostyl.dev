"""Анотація 6 реальних скріншотів WordPress 7.2 та Adminer (EAV vs 3NF PostgreSQL 16).

Запуск:
    uv run --python 3.13 --with pillow python3 tools/figures/cms/production-cms/cms-classification-and-legacy/annotate_all.py
"""
from __future__ import annotations

import json
import sys
from pathlib import Path

ROOT = Path("/Users/arakviel/Work/kostyl.dev")
sys.path.insert(0, str(ROOT / "tools/figures/cms"))
from _annotate import annotate_screenshot  # noqa: E402

RAW = ROOT / "tools/figures/cms/_raw/production-cms/cms-classification-and-legacy"
OUT = ROOT / "public/images/cms/production-cms/cms-classification-and-legacy"
OUT.mkdir(parents=True, exist_ok=True)


def b(name: str, key: str) -> tuple[int, int, int, int]:
    d = json.loads((RAW / f"{name}.boxes.json").read_text())[key]
    return (d["x"], d["y"], d["w"], d["h"])


def main() -> None:
    # 1. WordPress 7.2 Admin Dashboard
    annotate_screenshot(
        RAW / "01-wp-admin-dashboard.png",
        OUT / "01-wp-admin-dashboard.png",
        [
            {"box": (2, 2, 1436, 30), "num": 1, "color": "blue", "badge": "bottom-right"},
            {"box": (2, 36, 156, 470), "num": 2, "color": "amber", "badge": "top-right"},
            {"box": (182, 102, 1236, 412), "num": 3, "color": "violet", "badge": "top-right"},
            {"box": (182, 560, 608, 162), "num": 4, "color": "red", "badge": "top-right"},
            {"box": (812, 560, 606, 326), "num": 5, "color": "green", "badge": "top-right"},
        ],
        coord_scale=2.0,
    )

    # 2. WordPress 7.2 Plugins attack surface
    annotate_screenshot(
        RAW / "02-wp-plugins-surface.png",
        OUT / "02-wp-plugins-surface.png",
        [
            {"box": b("02-wp-plugins-surface", "add_btn"), "num": 1, "color": "red", "badge": "right"},
            {"box": b("02-wp-plugins-surface", "filters"), "num": 2, "color": "amber", "badge": "right"},
            {"box": b("02-wp-plugins-surface", "table"), "num": 3, "color": "blue", "badge": "top-right"},
            {"box": (1200, 218, 218, 156), "num": 4, "color": "violet", "badge": "bottom-right"},
        ],
        coord_scale=2.0,
    )

    # 3. Adminer -> WordPress wp_postmeta (EAV rows + serialized PHP)
    annotate_screenshot(
        RAW / "03-wp-adminer-postmeta-eav.png",
        OUT / "03-wp-adminer-postmeta-eav.png",
        [
            {"box": (292, 46, 922, 56), "num": 1, "color": "blue", "badge": "top-right"},
            {"box": (300, 248, 886, 330), "num": 2, "color": "red", "badge": "top-right"},
            {"box": (444, 396, 742, 26), "num": 3, "color": "amber", "badge": "right"},
            {"box": (10, 220, 232, 218), "num": 4, "color": "violet", "badge": "top-right"},
        ],
        coord_scale=2.0,
    )

    # 4. Adminer -> Payload 3 PostgreSQL 16 courses table (3NF)
    annotate_screenshot(
        RAW / "04-payload-adminer-courses-3nf.png",
        OUT / "04-payload-adminer-courses-3nf.png",
        [
            {"box": (292, 46, 938, 56), "num": 1, "color": "blue", "badge": "top-right"},
            {"box": (296, 344, 960, 26), "num": 2, "color": "green", "badge": "right"},
            {"box": (300, 380, 892, 130), "num": 3, "color": "green", "badge": "bottom-right"},
            {"box": (10, 220, 270, 480), "num": 4, "color": "violet", "badge": "top-right"},
        ],
        coord_scale=2.0,
    )

    # 5. Adminer -> wp_postmeta Structure (longtext + 0 FK)
    annotate_screenshot(
        RAW / "05-wp-adminer-postmeta-structure.png",
        OUT / "05-wp-adminer-postmeta-structure.png",
        [
            {"box": (300, 238, 462, 28), "num": 1, "color": "red", "badge": "right"},
            {"box": (300, 322, 198, 76), "num": 2, "color": "amber", "badge": "right"},
            {"box": (300, 434, 240, 56), "num": 3, "color": "red", "badge": "right"},
        ],
        coord_scale=2.0,
    )

    # 6. Adminer -> Payload 3 courses Structure (ENUM, NUMERIC, JSONB, 9 indexes)
    annotate_screenshot(
        RAW / "06-payload-adminer-courses-structure.png",
        OUT / "06-payload-adminer-courses-structure.png",
        [
            {"box": (300, 152, 660, 428), "num": 1, "color": "green", "badge": "top-right"},
            {"box": (300, 354, 488, 68), "num": 2, "color": "blue", "badge": "right"},
            {"box": (300, 622, 200, 214), "num": 3, "color": "violet", "badge": "right"},
        ],
        coord_scale=2.0,
    )

    print("Annotated all 6 screenshots successfully.")


if __name__ == "__main__":
    main()
