"""Анотування 11 реальних скріншотів Ghost 6.85 + Mailpit для Теми 5 (4x smooth)."""
from __future__ import annotations

import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[5]
sys.path.insert(0, str(ROOT / "tools" / "figures" / "cms"))

from _annotate import annotate_screenshot  # noqa: E402

RAW = ROOT / "tools" / "figures" / "cms" / "_raw" / "modern-cms" / "ghost-architecture"
OUT = ROOT / "public" / "images" / "cms" / "modern-cms" / "ghost-architecture"

# Playwright viewport 1440x870 @ deviceScaleFactor=2 -> 2880x1740 px
SCALE = 2.0


def rect(x1: float, y1: float, x2: float, y2: float) -> tuple[float, float, float, float]:
    return (x1, y1, x2 - x1, y2 - y1)


def main() -> None:
    # 1. Onboarding (/ghost/#/setup)
    annotate_screenshot(
        RAW / "01-ghost-onboarding.png",
        OUT / "docker-setup-and-admin-panel" / "01-ghost-onboarding.png",
        [
            {"num": 1, "box": rect(512, 326, 928, 404), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(512, 412, 928, 578), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(512, 586, 928, 662), "color": "amber", "badge": "left"},
            {"num": 4, "box": rect(512, 686, 928, 740), "color": "violet", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 2. Ghost 6 Analytics Dashboard
    annotate_screenshot(
        RAW / "02-ghost-dashboard.png",
        OUT / "docker-setup-and-admin-panel" / "02-ghost-dashboard.png",
        [
            {"num": 1, "box": rect(18, 20, 296, 118), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(18, 132, 296, 206), "color": "green", "badge": "right"},
            {"num": 3, "box": rect(18, 224, 296, 428), "color": "amber", "badge": "right"},
            {"num": 4, "box": rect(18, 434, 296, 502), "color": "violet", "badge": "right"},
            {"num": 5, "box": rect(18, 702, 296, 850), "color": "cyan", "badge": "right"},
            {"num": 6, "box": rect(344, 72, 1404, 850), "color": "red", "badge": "top-right"},
        ],
        coord_scale=SCALE,
    )

    # 3. Settings overview
    annotate_screenshot(
        RAW / "03-ghost-settings.png",
        OUT / "docker-setup-and-admin-panel" / "03-ghost-settings.png",
        [
            {"num": 1, "box": rect(20, 20, 296, 68), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(20, 82, 296, 338), "color": "green", "badge": "right"},
            {"num": 3, "box": rect(20, 354, 296, 526), "color": "amber", "badge": "right"},
            {"num": 4, "box": rect(20, 542, 296, 856), "color": "violet", "badge": "right"},
            {"num": 5, "box": rect(532, 124, 1226, 304), "color": "cyan", "badge": "top-right"},
            {"num": 6, "box": rect(532, 612, 1226, 816), "color": "red", "badge": "top-right"},
        ],
        coord_scale=SCALE,
    )

    # 4. Koenig Editor + "/" slash card menu
    annotate_screenshot(
        RAW / "04-koenig-editor-cards.png",
        OUT / "koenig-editor-and-content-modeling" / "01-koenig-editor-cards.png",
        [
            {"num": 1, "box": rect(336, 10, 1084, 218), "color": "blue", "badge": "top-left"},
            {"num": 2, "box": rect(338, 242, 1094, 392), "color": "green", "badge": "top-right"},
            {"num": 3, "box": rect(340, 368, 704, 800), "color": "violet", "badge": "left"},
            {"num": 4, "box": rect(708, 488, 1094, 650), "color": "amber", "badge": "top-right"},
            {"num": 5, "box": rect(336, 806, 392, 850), "color": "cyan", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 5. Post Settings sidebar
    annotate_screenshot(
        RAW / "05-post-settings-panel.png",
        OUT / "koenig-editor-and-content-modeling" / "02-post-settings-panel.png",
        [
            {"num": 1, "box": rect(898, 14, 1422, 58), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(1098, 76, 1420, 166), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(1098, 184, 1420, 254), "color": "amber", "badge": "left"},
            {"num": 4, "box": rect(1098, 272, 1420, 372), "color": "violet", "badge": "left"},
            {"num": 5, "box": rect(1098, 390, 1420, 460), "color": "red", "badge": "left"},
            {"num": 6, "box": rect(1098, 476, 1420, 724), "color": "cyan", "badge": "left"},
            {"num": 7, "box": rect(1098, 744, 1420, 862), "color": "blue", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 6a. Public Tags
    annotate_screenshot(
        RAW / "06-ghost-tags-public.png",
        OUT / "koenig-editor-and-content-modeling" / "03-ghost-tags-public.png",
        [
            {"num": 1, "box": rect(1066, 22, 1280, 66), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(1288, 22, 1406, 66), "color": "green", "badge": "bottom-right"},
            {"num": 3, "box": rect(342, 82, 1404, 468), "color": "amber", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )

    # 6b. Internal Tags (#featured-hero, #newsletter-digest)
    annotate_screenshot(
        RAW / "06b-ghost-tags-internal.png",
        OUT / "koenig-editor-and-content-modeling" / "04-ghost-tags-internal.png",
        [
            {"num": 1, "box": rect(1066, 22, 1280, 66), "color": "violet", "badge": "left"},
            {"num": 2, "box": rect(342, 114, 1404, 272), "color": "amber", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )

    # 7. Staff & Roles (Owner + Invited Editor/Author/Contributor)
    annotate_screenshot(
        RAW / "07-ghost-staff-roles.png",
        OUT / "roles-memberships-and-newsletters" / "01-ghost-staff-roles.png",
        [
            {"num": 1, "box": rect(552, 134, 920, 206), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(1080, 86, 1192, 126), "color": "green", "badge": "top-right"},
            {"num": 3, "box": rect(552, 214, 1004, 254), "color": "violet", "badge": "left"},
            {"num": 4, "box": rect(552, 260, 1194, 464), "color": "amber", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 8. Members screen
    annotate_screenshot(
        RAW / "08-ghost-members.png",
        OUT / "roles-memberships-and-newsletters" / "02-ghost-members.png",
        [
            {"num": 1, "box": rect(18, 432, 296, 468), "color": "blue", "badge": "right"},
            {"num": 2, "box": rect(1076, 22, 1406, 66), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(344, 82, 1404, 444), "color": "amber", "badge": "top-left"},
            {"num": 4, "box": rect(344, 462, 1404, 598), "color": "violet", "badge": "top-left"},
        ],
        coord_scale=SCALE,
    )

    # 9. Publish Flow modal
    annotate_screenshot(
        RAW / "09-ghost-publish-flow.png",
        OUT / "roles-memberships-and-newsletters" / "03-ghost-publish-flow.png",
        [
            {"num": 1, "box": rect(420, 288, 1020, 448), "color": "blue", "badge": "left"},
            {"num": 2, "box": rect(420, 462, 1020, 508), "color": "green", "badge": "left"},
            {"num": 3, "box": rect(420, 518, 1020, 564), "color": "amber", "badge": "left"},
            {"num": 4, "box": rect(420, 584, 642, 646), "color": "violet", "badge": "left"},
        ],
        coord_scale=SCALE,
    )

    # 10. Mailpit intercepted Magic Link + Staff Invites
    annotate_screenshot(
        RAW / "10-mailpit-magic-link.png",
        OUT / "roles-memberships-and-newsletters" / "04-mailpit-magic-link.png",
        [
            {"num": 1, "box": rect(10, 106, 348, 548), "color": "blue", "badge": "top-right"},
            {"num": 2, "box": rect(358, 62, 1054, 204), "color": "green", "badge": "top-right"},
            {"num": 3, "box": rect(632, 418, 888, 474), "color": "amber", "badge": "left"},
            {"num": 4, "box": rect(632, 636, 1164, 714), "color": "violet", "badge": "left"},
        ],
        coord_scale=SCALE,
    )


if __name__ == "__main__":
    main()
