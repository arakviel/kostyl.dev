"""Анотування 7 реальних скріншотів Ghost 6.85 та теми devpulse-theme для Теми 6 (4x smooth)."""
from __future__ import annotations

import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[5]
sys.path.insert(0, str(ROOT / "tools" / "figures" / "cms"))

from _annotate import annotate_screenshot  # noqa: E402

RAW = ROOT / "tools" / "figures" / "cms" / "_raw" / "modern-cms" / "ghost-content-site"
OUT = ROOT / "public" / "images" / "cms" / "modern-cms" / "ghost-content-site"

SCALE = 2.0


def rect(x1: float, y1: float, x2: float, y2: float) -> tuple[float, float, float, float]:
    return (x1, y1, x2 - x1, y2 - y1)


def main() -> None:
    # 1. Design & branding -> Theme custom settings from package.json
    annotate_screenshot(
        RAW / "01-design-custom-settings.png",
        OUT / "theme-anatomy-and-handlebars" / "01-design-custom-settings.png",
        [
            {"num": 1, "box": rect(48, 42, 988, 90), "color": "blue", "badge": "top-left"},
            {"num": 2, "box": rect(48, 106, 988, 832), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(1024, 108, 1402, 404), "color": "violet", "badge": "left"},
            {"num": 4, "box": rect(1024, 418, 1402, 608), "color": "amber", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 2. Settings -> Labs (Redirects & Routes)
    annotate_screenshot(
        RAW / "02-labs-routes-redirects.png",
        OUT / "dynamic-routing-yaml" / "01-labs-routes-redirects.png",
        [
            {"num": 1, "box": rect(20, 734, 296, 858), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(552, 654, 1204, 720), "color": "amber", "badge": "left"},
            {"num": 3, "box": rect(552, 724, 1204, 794), "color": "green", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 3. Installed themes (devpulse-theme Active)
    annotate_screenshot(
        RAW / "03-installed-themes.png",
        OUT / "theme-validation-and-assets" / "01-installed-themes.png",
        [
            {"num": 1, "box": rect(54, 54, 274, 96), "color": "blue", "badge": "top-left"},
            {"num": 2, "box": rect(1184, 54, 1390, 96), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(80, 184, 1362, 248), "color": "amber", "badge": "top-left"},
            {"num": 4, "box": rect(80, 254, 1362, 374), "color": "violet", "badge": "bottom-left"},
        ],
        coord_scale=SCALE,
    )

    # 4. Live DevPulse homepage rendered with devpulse-theme
    annotate_screenshot(
        RAW / "04-devpulse-live-home.png",
        OUT / "theme-validation-and-assets" / "02-devpulse-live-home.png",
        [
            {"num": 1, "box": rect(152, 10, 1288, 64), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(152, 106, 920, 254), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(174, 300, 1266, 520), "color": "violet", "badge": "left"},
            {"num": 4, "box": rect(966, 542, 1292, 588), "color": "amber", "badge": "left"},
            {"num": 5, "box": rect(152, 596, 916, 856), "color": "cyan", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 5. Live DevPulse article page rendered with devpulse-theme
    annotate_screenshot(
        RAW / "05-devpulse-live-post.png",
        OUT / "theme-validation-and-assets" / "03-devpulse-live-post.png",
        [
            {"num": 1, "box": rect(316, 104, 1124, 396), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(316, 432, 1124, 560), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(316, 572, 1124, 702), "color": "amber", "badge": "left"},
            {"num": 4, "box": rect(316, 724, 1124, 864), "color": "violet", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 6. Custom Integration (Content API Key, Admin API Key, API URL, Webhooks)
    annotate_screenshot(
        RAW / "06-custom-integration-webhooks.png",
        OUT / "content-and-admin-api" / "01-custom-integration-webhooks.png",
        [
            {"num": 1, "box": rect(504, 146, 1058, 288), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(504, 308, 1058, 372), "color": "green", "badge": "right"},
            {"num": 3, "box": rect(504, 376, 1058, 440), "color": "red", "badge": "right"},
            {"num": 4, "box": rect(504, 444, 1058, 508), "color": "cyan", "badge": "right"},
            {"num": 5, "box": rect(380, 532, 1060, 718), "color": "violet", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 7. Settings -> Import/Export (Migration tools)
    annotate_screenshot(
        RAW / "07-migration-export-labs.png",
        OUT / "ghost-production-and-migration" / "01-migration-export-labs.png",
        [
            {"num": 1, "box": rect(20, 734, 296, 858), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(532, 68, 1226, 408), "color": "green", "badge": "top-left"},
            {"num": 3, "box": rect(532, 440, 1226, 858), "color": "amber", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )


if __name__ == "__main__":
    main()
