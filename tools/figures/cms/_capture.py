"""Playwright-утиліта для зняття чистих скріншотів веб-CMS та збору координат DOM-елементів.

Використовується у скриптах захоплення:
    uv run --python 3.13 --with playwright --with pillow python <script>.py
"""
from __future__ import annotations

import json
from pathlib import Path


def capture_with_boxes(
    page,
    raw_png: str | Path,
    selectors: dict[str, str],
    *,
    full_page: bool = False,
    wait_ms: int = 400,
) -> dict[str, list[float]]:
    """Зберігає PNG та JSON із координатами `(x, y, width, height)` у CSS-пікселях."""
    raw_png = Path(raw_png)
    raw_png.parent.mkdir(parents=True, exist_ok=True)
    if wait_ms > 0:
        page.wait_for_timeout(wait_ms)

    boxes: dict[str, list[float]] = {}
    for key, sel in selectors.items():
        loc = page.locator(sel).first
        if loc.count() == 0:
            raise RuntimeError(f"Селектор не знайдено: {key!r} -> {sel!r}")
        bb = loc.bounding_box()
        if bb is None:
            raise RuntimeError(f"Елемент прихований (bounding_box is None): {key!r} -> {sel!r}")
        boxes[key] = [bb["x"], bb["y"], bb["width"], bb["height"]]

    page.screenshot(path=str(raw_png), full_page=full_page)
    json_path = raw_png.with_suffix(".boxes.json")
    json_path.write_text(json.dumps(boxes, indent=2, ensure_ascii=False), encoding="utf-8")
    return boxes
