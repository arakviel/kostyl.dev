"""Анотація 3 реальних скріншотів для Тем 9–10 (GraphQL Playground, API Tab Inspector, Instructor RBAC).

Запуск:
    uv run --python 3.13 --with pillow python3 tools/figures/cms/production-cms/annotate_t9_12.py
"""
from __future__ import annotations

import sys
from pathlib import Path

ROOT = Path("/Users/arakviel/Work/kostyl.dev")
sys.path.insert(0, str(ROOT / "tools/figures/cms"))
from _annotate import annotate_screenshot  # noqa: E402

RAW = ROOT / "tools/figures/cms/_raw/production-cms"
OUT = ROOT / "public/images/cms/production-cms"


def main() -> None:
    jobs: list[tuple[str, list[dict], float]] = [
        (
            "integrations-api-and-analytics/01-payload-graphql-playground.png",
            [
                {"box": (16, 76, 650, 340), "num": 1, "color": "blue", "badge": "bottom-right"},
                {"box": (686, 122, 64, 64), "num": 2, "color": "amber", "badge": "bottom"},
                {"box": (758, 114, 610, 645), "num": 3, "color": "green", "badge": "top-left"},
                {"box": (1338, 40, 100, 195), "num": 4, "color": "violet", "badge": "left"},
            ],
            2.0,
        ),
        (
            "integrations-api-and-analytics/02-payload-api-tab-json.png",
            [
                {"box": (1140, 68, 250, 46), "num": 1, "color": "violet", "badge": "left"},
                {"box": (44, 152, 530, 286), "num": 2, "color": "blue", "badge": "bottom-right"},
                {"box": (600, 134, 792, 745), "num": 3, "color": "green", "badge": "top-left"},
            ],
            2.0,
        ),
        (
            "users-roles-and-rbac/01-payload-instructor-account.png",
            [
                {"box": (48, 56, 360, 48), "num": 1, "color": "blue", "badge": "right"},
                {"box": (46, 514, 1348, 78), "num": 2, "color": "amber", "badge": "top-right"},
                {"box": (46, 792, 1348, 102), "num": 3, "color": "green", "badge": "top-right"},
            ],
            2.0,
        ),
    ]

    for rel, anns, scale in jobs:
        out_path = annotate_screenshot(RAW / rel, OUT / rel, anns, coord_scale=scale)
        print(f"Annotated -> {out_path.relative_to(ROOT)}")


if __name__ == "__main__":
    main()
