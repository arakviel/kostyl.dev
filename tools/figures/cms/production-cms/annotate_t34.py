"""Анотація 4 реальних скріншотів для Тем 3–4 (Adminer PG16, Foreign Keys, Mailpit, MinIO S3).

Запуск:
    uv run --python 3.13 --with pillow python3 tools/figures/cms/production-cms/annotate_t34.py
"""
from __future__ import annotations

import sys
from pathlib import Path

ROOT = Path("/Users/arakviel/Work/kostyl.dev")
sys.path.insert(0, str(ROOT / "tools/figures/cms"))
from _annotate import annotate_screenshot  # noqa: E402

RAW_T3 = ROOT / "tools/figures/cms/_raw/production-cms/cms-architecture-and-plugins"
OUT_T3 = ROOT / "public/images/cms/production-cms/cms-architecture-and-plugins"
RAW_T4 = ROOT / "tools/figures/cms/_raw/production-cms/installation-hosting-and-env"
OUT_T4 = ROOT / "public/images/cms/production-cms/installation-hosting-and-env"


def main() -> None:
    # 1. Adminer -> Payload PG16 schema overview (26 tables)
    annotate_screenshot(
        RAW_T3 / "01-adminer-payload-db-overview.png",
        OUT_T3 / "01-adminer-payload-db-overview.png",
        [
            {"box": (296, 178, 250, 30), "num": 1, "color": "blue", "badge": "right"},
            {"box": (300, 300, 1104, 152), "num": 2, "color": "amber", "badge": "top-right"},
            {"box": (300, 460, 1104, 178), "num": 3, "color": "green", "badge": "top-right"},
            {"box": (300, 646, 1104, 162), "num": 4, "color": "violet", "badge": "top-right"},
        ],
        coord_scale=2.0,
    )

    # 2. Adminer -> public.courses Foreign Keys
    annotate_screenshot(
        RAW_T3 / "02-adminer-courses-foreign-keys.png",
        OUT_T3 / "02-adminer-courses-foreign-keys.png",
        [
            {"box": (300, 382, 192, 204), "num": 1, "color": "violet", "badge": "right"},
            {"box": (300, 666, 488, 120), "num": 2, "color": "blue", "badge": "right"},
            {"box": (510, 672, 134, 108), "num": 3, "color": "green", "badge": "bottom"},
        ],
        coord_scale=2.0,
    )

    # 3. Mailpit Web UI (Ukrainian SMTP emails)
    annotate_screenshot(
        RAW_T4 / "01-mailpit-cms-email.png",
        OUT_T4 / "01-mailpit-cms-email.png",
        [
            {"box": (12, 108, 336, 198), "num": 1, "color": "blue", "badge": "bottom-right"},
            {"box": (360, 68, 700, 126), "num": 2, "color": "green", "badge": "right"},
            {"box": (364, 210, 340, 42), "num": 3, "color": "amber", "badge": "right"},
            {"box": (364, 260, 620, 96), "num": 4, "color": "violet", "badge": "right"},
        ],
        coord_scale=2.0,
    )

    # 4. MinIO Console (payload-media S3 bucket with 3 PNG objects)
    annotate_screenshot(
        RAW_T4 / "02-minio-console.png",
        OUT_T4 / "02-minio-console.png",
        [
            {"box": (12, 240, 224, 42), "num": 1, "color": "blue", "badge": "right"},
            {"box": (278, 118, 700, 64), "num": 2, "color": "amber", "badge": "right"},
            {"box": (296, 240, 1076, 174), "num": 3, "color": "green", "badge": "bottom-right"},
        ],
        coord_scale=2.0,
    )

    print("Annotated all 4 screenshots for Topics 3-4.")


if __name__ == "__main__":
    main()
