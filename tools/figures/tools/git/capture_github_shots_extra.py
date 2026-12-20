"""Додаткові реальні анотовані скріншоти GitHub (arakviel/dev-notes-demo) і GitHub Pages."""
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
CHROME = "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"


def box_for(page, selector: str, pad: int = 4, max_h: int = 885):
    loc = page.locator(selector).first
    if loc.count() == 0:
        return None
    bb = loc.bounding_box()
    if not bb or bb["width"] < 8 or bb["height"] < 8:
        return None
    if bb["y"] >= 860 or bb["x"] >= 1400:
        return None
    return (
        max(0, bb["x"] - pad),
        max(0, bb["y"] - pad),
        min(bb["width"] + pad * 2, 1432 - max(0, bb["x"] - pad)),
        min(bb["height"] + pad * 2, max_h - max(0, bb["y"] - pad)),
    )


def save_shot(page, raw_name: str, out_rel: str, specs: list[tuple[str, int, str]], vw: int = 1440, vh: int = 900):
    raw_path = RAW_DIR / raw_name
    out_path = PUB_DIR / out_rel
    out_path.parent.mkdir(parents=True, exist_ok=True)
    page.screenshot(path=str(raw_path), full_page=False)
    zones = []
    for sel, num, color in specs:
        bb = box_for(page, sel, max_h=vh - 10)
        if bb and bb[2] >= 14 and bb[3] >= 14 and bb[0] + bb[2] <= vw:
            zones.append({"box": bb, "num": num, "color": color})
    if zones:
        annotate_screenshot(raw_path, out_path, zones, coord_scale=2.0)
    else:
        raw_path.replace(out_path)
    print(f"{out_path} (zones={len(zones)})")


def main():
    with sync_playwright() as p:
        browser = p.chromium.launch(headless=True, executable_path=CHROME)
        ctx = browser.new_context(viewport={"width": 1440, "height": 900}, device_scale_factor=2)
        page = ctx.new_page()

        # 1. README.md, прокручений на головній репо
        page.goto("https://github.com/arakviel/dev-notes-demo", wait_until="networkidle", timeout=60000)
        time.sleep(1.2)
        readme = page.locator("article.markdown-body").first
        if readme.count() > 0:
            readme.scroll_into_view_if_needed()
            time.sleep(0.5)
        save_shot(
            page,
            "gh-readme.png",
            "github-and-remotes/github-repository/02-github-readme-view.png",
            [
                ("article.markdown-body", 1, "blue"),
            ],
        )

        # 2. Історія файлу about.html
        page.goto("https://github.com/arakviel/dev-notes-demo/commits/main/about.html", wait_until="networkidle", timeout=60000)
        time.sleep(1.2)
        save_shot(
            page,
            "gh-about-history.png",
            "github-and-remotes/github-history-and-releases/03-github-file-history.png",
            [
                ("h1, div[class*='Header']", 1, "blue"),
                ("ul[data-testid='commit-row-item'], li[data-testid='commit-row-item']", 2, "green"),
            ],
        )

        # 3. Compare URL (46c5f79...7fe8bc1)
        page.goto("https://github.com/arakviel/dev-notes-demo/compare/46c5f79...7fe8bc1", wait_until="networkidle", timeout=60000)
        time.sleep(1.2)
        save_shot(
            page,
            "gh-compare.png",
            "github-and-remotes/github-history-and-releases/04-github-compare.png",
            [
                ("div.range-editor", 1, "blue"),
                ("div.file", 2, "green"),
            ],
        )

        # 4. Список гілок
        page.goto("https://github.com/arakviel/dev-notes-demo/branches", wait_until="networkidle", timeout=60000)
        time.sleep(1.2)
        save_shot(
            page,
            "gh-branches.png",
            "branches-and-collaboration/feature-workflow-and-local-merge/02-github-branches.png",
            [
                ("table", 1, "blue"),
            ],
        )

        # 5. Вкладка Checks у PR #1
        page.goto("https://github.com/arakviel/dev-notes-demo/pull/1/checks", wait_until="networkidle", timeout=60000)
        time.sleep(1.2)
        save_shot(
            page,
            "gh-pr-checks.png",
            "branches-and-collaboration/team-governance-and-ai-review/02-github-pr-checks.png",
            [
                ("div.checks-list-item, aside", 1, "green"),
                ("div.CheckRun, main", 2, "blue"),
            ],
        )

        # 6. Вкладка Actions
        page.goto("https://github.com/arakviel/dev-notes-demo/actions", wait_until="networkidle", timeout=60000)
        time.sleep(1.2)
        save_shot(
            page,
            "gh-actions.png",
            "branches-and-collaboration/team-governance-and-ai-review/03-github-actions-list.png",
            [
                ("div.Box-row", 1, "green"),
            ],
        )

        # 7. Жива сторінка articles.html із фільтром
        page.goto("https://arakviel.github.io/dev-notes-demo/articles.html", wait_until="networkidle", timeout=60000)
        time.sleep(0.8)
        save_shot(
            page,
            "gh-pages-articles.png",
            "conflicts-and-recovery/repository-audit-and-github-pages/05-github-pages-articles.png",
            [
                ("div.filters", 1, "blue"),
                ("section.cards", 2, "green"),
            ],
        )

        # 8. Кастомна сторінка 404.html
        page.goto("https://arakviel.github.io/dev-notes-demo/no-such-page", wait_until="networkidle", timeout=60000)
        time.sleep(0.8)
        save_shot(
            page,
            "gh-pages-404.png",
            "conflicts-and-recovery/repository-audit-and-github-pages/04-github-pages-404.png",
            [
                ("main.container", 1, "red"),
            ],
        )

        # 9. Мобільний вигляд сайту 390x844
        mctx = browser.new_context(viewport={"width": 390, "height": 844}, device_scale_factor=2)
        mpage = mctx.new_page()
        mpage.goto("https://arakviel.github.io/dev-notes-demo/", wait_until="networkidle", timeout=60000)
        time.sleep(0.8)
        mpage.locator("button.nav-toggle").click()
        time.sleep(0.4)
        save_shot(
            mpage,
            "gh-pages-mobile.png",
            "conflicts-and-recovery/repository-audit-and-github-pages/03-github-pages-mobile.png",
            [
                ("nav.site-nav", 1, "blue"),
            ],
            vw=390,
            vh=844,
        )

        browser.close()


if __name__ == "__main__":
    main()
