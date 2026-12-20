"""Анотування скріншотів CMS: 4x supersampled (антиаліасинг) кольорові рамки + гладкі бейджі.

Запуск (приклад):
    uv run --python 3.13 --with pillow python tools/figures/cms/_annotate.py
"""
from __future__ import annotations

import json
from pathlib import Path
from typing import Iterable

from PIL import Image, ImageDraw, ImageFilter, ImageFont

PALETTE: dict[str, tuple[int, int, int]] = {
    "blue": (37, 99, 235),     # #2563EB
    "red": (220, 38, 38),      # #DC2626
    "green": (22, 163, 74),    # #16A34A
    "amber": (217, 119, 6),    # #D97706
    "violet": (124, 58, 237),  # #7C3AED
    "cyan": (8, 145, 178),     # #0891B2
}

DEFAULT_ORDER = ["blue", "green", "amber", "red", "violet", "cyan"]
BORDER_COLOR = (203, 213, 225)  # #CBD5E1


def _load_bold_font(size: int) -> ImageFont.FreeTypeFont | ImageFont.ImageFont:
    candidates = [
        "/System/Library/Fonts/SFNS.ttf",
        "/System/Library/Fonts/Supplemental/Arial Bold.ttf",
        "/System/Library/Fonts/HelveticaNeue.ttc",
        "/System/Library/Fonts/Helvetica.ttc",
        "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf",
    ]
    for path in candidates:
        if Path(path).exists():
            try:
                return ImageFont.truetype(path, size=size)
            except OSError:
                continue
    return ImageFont.load_default()


def annotate_screenshot(
    raw_path: str | Path,
    out_path: str | Path,
    annotations: Iterable[dict],
    *,
    coord_scale: float = 1.0,
    line_width: float = 3.0,
    radius: int = 9,
    badge_radius: int = 16,
    fill_alpha: int = 20,
    outer_border: bool = True,
    supersample: int = 4,
) -> Path:
    """Накладає гладкі 4x-антиаліасні рамки й бейджі з легкою тінню на скріншот."""
    raw_path = Path(raw_path)
    out_path = Path(out_path)
    out_path.parent.mkdir(parents=True, exist_ok=True)

    base = Image.open(raw_path).convert("RGBA")
    W, H = base.size

    ui_scale = 1.6 if W >= 2000 else 1.0
    ss = supersample

    lw = max(2, int(round(line_width * ui_scale * ss)))
    rad = max(4, int(round(radius * ui_scale * ss)))
    br = max(13, int(round(badge_radius * ui_scale * ss)))
    halo = int(round(2.5 * ui_scale * ss))
    font = _load_bold_font(int(round(br * 1.08)))

    # Малюємо рамки та бейджі на 4x-полотні, потім гладко зменшуємо LANCZOS
    hi_frames = Image.new("RGBA", (W * ss, H * ss), (0, 0, 0, 0))
    fdraw = ImageDraw.Draw(hi_frames)

    hi_shadows = Image.new("RGBA", (W * ss, H * ss), (0, 0, 0, 0))
    sdraw = ImageDraw.Draw(hi_shadows)

    hi_badges = Image.new("RGBA", (W * ss, H * ss), (0, 0, 0, 0))
    bdraw = ImageDraw.Draw(hi_badges)

    items = list(annotations)
    badges_to_draw = []

    for idx, item in enumerate(items):
        num = item.get("num", idx + 1)
        x, y, w, h = item["box"]
        pad = int(round(item.get("pad", 4) * ui_scale))
        x1 = max(2, int(round(x * coord_scale)) - pad)
        y1 = max(2, int(round(y * coord_scale)) - pad)
        x2 = min(W - 3, int(round((x + w) * coord_scale)) + pad)
        y2 = min(H - 3, int(round((y + h) * coord_scale)) + pad)

        cname = item.get("color") or DEFAULT_ORDER[idx % len(DEFAULT_ORDER)]
        rgb = PALETTE[cname] if isinstance(cname, str) else tuple(cname)

        sx1, sy1, sx2, sy2 = x1 * ss, y1 * ss, x2 * ss, y2 * ss

        if fill_alpha > 0:
            fdraw.rounded_rectangle(
                [sx1, sy1, sx2, sy2],
                radius=rad,
                fill=(*rgb, fill_alpha),
            )
        fdraw.rounded_rectangle(
            [sx1, sy1, sx2, sy2],
            radius=rad,
            outline=(*rgb, 240),
            width=lw,
        )

        # Координати центру бейджа у 1x-пікселях
        br1 = int(round(badge_radius * ui_scale))
        pos = item.get("badge", "top-left")
        if pos == "top-left":
            bx, by = x1 + br1 // 3, y1
        elif pos == "top-right":
            bx, by = x2 - br1 // 3, y1
        elif pos == "bottom-left":
            bx, by = x1 + br1 // 3, y2
        elif pos == "bottom-right":
            bx, by = x2 - br1 // 3, y2
        elif pos == "left":
            bx, by = x1 - br1 - 6, (y1 + y2) // 2
        elif pos == "right":
            bx, by = x2 + br1 + 6, (y1 + y2) // 2
        elif pos == "top":
            bx, by = (x1 + x2) // 2, y1 - br1 - 4
        elif pos == "bottom":
            bx, by = (x1 + x2) // 2, y2 + br1 + 4
        else:
            bx, by = x1, y1

        margin = br1 + 6
        bx = max(margin, min(W - margin, bx))
        by = max(margin, min(H - margin, by))
        badges_to_draw.append((bx * ss, by * ss, str(num), rgb))

    # М'яка тінь + білий ореол + гладкий бейдж
    shadow_dy = int(round(2.5 * ui_scale * ss))
    for bx, by, label, rgb in badges_to_draw:
        sdraw.ellipse(
            [bx - br - halo, by - br - halo + shadow_dy, bx + br + halo, by + br + halo + shadow_dy],
            fill=(15, 23, 42, 68),
        )
        bdraw.ellipse(
            [bx - br - halo, by - br - halo, bx + br + halo, by + br + halo],
            fill=(255, 255, 255, 255),
        )
        bdraw.ellipse(
            [bx - br, by - br, bx + br, by + br],
            fill=(*rgb, 255),
        )
        bbox = bdraw.textbbox((0, 0), label, font=font)
        tw = bbox[2] - bbox[0]
        th = bbox[3] - bbox[1]
        tx = bx - tw / 2 - bbox[0]
        ty = by - th / 2 - bbox[1]
        bdraw.text((tx, ty), label, font=font, fill=(255, 255, 255, 255))

    # Зменшуємо шари до 1x із LANCZOS для ідеального антиаліасингу
    frames_1x = hi_frames.resize((W, H), Image.Resampling.LANCZOS)
    shadows_1x = hi_shadows.resize((W, H), Image.Resampling.LANCZOS).filter(
        ImageFilter.GaussianBlur(radius=max(1.5, 2.2 * ui_scale))
    )
    badges_1x = hi_badges.resize((W, H), Image.Resampling.LANCZOS)

    result = Image.alpha_composite(base, frames_1x)
    result = Image.alpha_composite(result, shadows_1x)
    result = Image.alpha_composite(result, badges_1x).convert("RGB")

    if outer_border:
        odraw = ImageDraw.Draw(result)
        odraw.rectangle([0, 0, W - 1, H - 1], outline=BORDER_COLOR, width=max(1, int(round(1.2 * ui_scale))))

    result.save(out_path, format="PNG", optimize=True)
    print(out_path)
    return out_path


def load_boxes_json(path: str | Path) -> dict:
    return json.loads(Path(path).read_text(encoding="utf-8"))
