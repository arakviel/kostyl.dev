"""Анотування 5 реальних скріншотів Statamic 6 GraphiQL, Antlers + Vue 3.5 Island та Standalone Vue 3.5 + Vite 8 Headless SPA для Теми 12."""
from __future__ import annotations

import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[5]
sys.path.insert(0, str(ROOT / "tools" / "figures" / "cms"))

from _annotate import annotate_screenshot  # noqa: E402

RAW = ROOT / "tools" / "figures" / "cms" / "_raw" / "modern-cms" / "statamic-frontend-vue"
OUT = ROOT / "public" / "images" / "cms" / "modern-cms" / "statamic-frontend-vue"

SCALE = 2.0


def rect(x1: float, y1: float, x2: float, y2: float) -> tuple[float, float, float, float]:
    return (x1, y1, x2 - x1, y2 - y1)


def main() -> None:
    # 1. GraphiQL Playground (Lecture 2)
    annotate_screenshot(
        RAW / "01-cp-graphiql-playground.png",
        OUT / "graphql-api" / "01-cp-graphiql-playground.png",
        [
            {"num": 1, "box": rect(64, 14, 412, 854), "color": "blue", "badge": "top-right"},
            {"num": 2, "box": rect(446, 62, 848, 560), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(858, 62, 916, 260), "color": "amber", "badge": "bottom"},
            {"num": 4, "box": rect(944, 62, 1424, 854), "color": "violet", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )

    # 2. Live Antlers SSR + Vue 3.5 Interactive Island (Lecture 3)
    annotate_screenshot(
        RAW / "02-live-antlers-vue-island.png",
        OUT / "vue3-vite-integration" / "01-live-antlers-vue-island.png",
        [
            {"num": 1, "box": rect(178, 108, 654, 240), "color": "blue", "badge": "top-left"},
            {"num": 2, "box": rect(178, 290, 1262, 358), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(178, 378, 896, 824), "color": "amber", "badge": "top-right"},
        ],
        coord_scale=SCALE,
    )

    # 3. Standalone Vue 3.5 SPA — REST Content API mode (Lecture 4)
    annotate_screenshot(
        RAW / "03-vue-spa-catalog-rest.png",
        OUT / "headless-spa-with-vue" / "01-vue-spa-catalog-rest.png",
        [
            {"num": 1, "box": rect(166, 10, 1272, 56), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(732, 94, 1274, 258), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(168, 272, 1272, 314), "color": "amber", "badge": "left"},
            {"num": 4, "box": rect(168, 356, 1272, 774), "color": "violet", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )

    # 4. Standalone Vue 3.5 SPA — GraphQL API mode (Lecture 4)
    annotate_screenshot(
        RAW / "04-vue-spa-catalog-graphql.png",
        OUT / "headless-spa-with-vue" / "02-vue-spa-catalog-graphql.png",
        [
            {"num": 1, "box": rect(870, 96, 1272, 240), "color": "green", "badge": "top-left"},
            {"num": 2, "box": rect(316, 266, 438, 306), "color": "blue", "badge": "bottom"},
            {"num": 3, "box": rect(168, 350, 1272, 768), "color": "amber", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )

    # 5. Standalone Vue 3.5 SPA — Course Detail with Bard Sets (Lecture 4)
    annotate_screenshot(
        RAW / "05-vue-spa-course-bard-blocks.png",
        OUT / "headless-spa-with-vue" / "03-vue-spa-course-bard-blocks.png",
        [
            {"num": 1, "box": rect(168, 128, 1118, 166), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(326, 412, 1114, 518), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(326, 588, 1114, 738), "color": "amber", "badge": "left"},
        ],
        coord_scale=SCALE,
    )


if __name__ == "__main__":
    main()
