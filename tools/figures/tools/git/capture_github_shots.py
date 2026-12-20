"""Зняття та анотування реальних публічних скріншотів GitHub (arakviel/dev-notes-demo) і GitHub Pages."""
from __future__ import annotations

import sys
import time
from pathlib import Path

from playwright.sync_api import sync_playwright

ROOT = Path(__file__).resolve().parents[4]
sys.path.insert(0, str(ROOT / "tools" / "figures" / "cms"))
from _annotate import annotate_screenshot  # noqa: E402

RAW_DIR = ROOT / "tools" / "figures" / "tools" / "git" / "_raw"
PUB_DIR = ROOT / "public" / "images" / "tools" / "git"
RAW_DIR.mkdir(parents=True, exist_ok=True)


def box_for(page, selector: str, pad: int = 4):
    loc = page.locator(selector).first
    if loc.count() == 0:
        return None
    bb = loc.bounding_box()
    if not bb or bb["width"] < 5 or bb["height"] < 5:
        return None
    return (
        max(0, bb["x"] - pad),
        max(0, bb["y"] - pad),
        bb["width"] + pad * 2,
        bb["height"] + pad * 2,
    )


def save_shot(page, raw_name: str, out_rel: str, specs: list[tuple[str, int, str]]):
    raw_path = RAW_DIR / raw_name
    out_path = PUB_DIR / out_rel
    out_path.parent.mkdir(parents=True, exist_ok=True)
    page.screenshot(path=str(raw_path), full_page=False)
    zones = []
    for sel, num, color in specs:
        bb = box_for(page, sel)
        if bb:
            x, y, w, h = bb
            if y >= 860 or x >= 1400:
                continue
            h = min(h, 888 - y)
            w = min(w, 1430 - x)
            if h < 12 or w < 12:
                continue
            zones.append({
                "box": (x, y, w, h),
                "num": num,
                "color": color,
            })
    if zones:
        annotate_screenshot(raw_path, out_path, zones, coord_scale=2.0)
    else:
        raw_path.replace(out_path)
    print(f"{out_path} (zones={len(zones)})")


def main():
    with sync_playwright() as p:
        browser = p.chromium.launch(headless=True, executable_path="/Applications/Google Chrome.app/Contents/MacOS/Google Chrome")
        ctx = browser.new_context(viewport={"width": 1440, "height": 900}, device_scale_factor=2)
        page = ctx.new_page()

        # 1. Головна сторінка репозиторію arakviel/dev-notes-demo
        page.goto("https://github.com/arakviel/dev-notes-demo", wait_until="networkidle", timeout=60000)
        time.sleep(1.5)
        save_shot(
            page,
            "gh-repo-home.png",
            "github-and-remotes/github-repository/01-github-repo-home.png",
            [
                ("strong[itemprop='name']", 1, "blue"),
                ("nav[aria-label='Repository']", 2, "green"),
                ("div.react-directory-row, table[aria-labelledby='folders-and-files']", 3, "amber"),
                ("article.markdown-body", 4, "violet"),
            ],
        )

        # 2. Сторінка коміту 7fe8bc1
        page.goto("https://github.com/arakviel/dev-notes-demo/commit/7fe8bc1", wait_until="networkidle", timeout=60000)
        time.sleep(1.5)
        save_shot(
            page,
            "gh-commit.png",
            "github-and-remotes/github-history-and-releases/02-github-commit.png",
            [
                ("h1, div[class*='CommitHeader']", 1, "blue"),
                ("div[class*='diff-view'], div[id^='diff-']", 2, "green"),
            ],
        )

        # 3. Pull Request #1 (Conversation + статус-чек Actions)
        page.goto("https://github.com/arakviel/dev-notes-demo/pull/1", wait_until="networkidle", timeout=60000)
        time.sleep(1.5)
        save_shot(
            page,
            "gh-pr-overview.png",
            "branches-and-collaboration/pull-requests-and-merge-strategies/01-github-pr-page.png",
            [
                ("bdi.js-issue-title", 1, "blue"),
                ("div.gh-header-meta", 2, "green"),
                ("nav[aria-label='Pull request tabs']", 3, "amber"),
                ("div.js-comment-body, td.comment-body", 4, "violet"),
            ],
        )

        # 4. Pull Request #1 (Files changed)
        page.goto("https://github.com/arakviel/dev-notes-demo/pull/1/files", wait_until="networkidle", timeout=60000)
        time.sleep(1.5)
        save_shot(
            page,
            "gh-pr-files.png",
            "branches-and-collaboration/code-review-and-sync/01-github-pr-files.png",
            [
                ("div.file-header, div[class*='DiffFileHeader']", 1, "blue"),
                ("div.file .data, table.diff-table", 2, "green"),
            ],
        )

        # 5. Опублікований живий сайт GitHub Pages
        page.goto("https://arakviel.github.io/dev-notes-demo/", wait_until="networkidle", timeout=60000)
        time.sleep(1.0)
        save_shot(
            page,
            "gh-pages-live.png",
            "conflicts-and-recovery/repository-audit-and-github-pages/02-github-pages-live.png",
            [
                ("header.site-header", 1, "blue"),
                ("section.hero", 2, "green"),
                ("section.cards", 3, "amber"),
            ],
        )

        browser.close()


if __name__ == "__main__":
    main()
