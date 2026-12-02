#!/usr/bin/env python3
"""HTML -> PNG для схем, де важливе точне вирівнювання тексту (підсвічений код, підписи, таблиці).

tools/figures-html/<шлях>/NN-name.html -> public/images/<шлях>/NN-name.png
Розмір задає перший рядок файла: <!-- size: 1240x330 -->. Масштаб 2x, headless Chrome без залежностей.
Використання: python3 tools/figures-html/render.py tools/figures-html/csharp/oop/classes-objects/01-class-anatomy.html [...]
"""
import re
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent
PUBLIC = ROOT.parents[1] / "public" / "images"
CHROME = "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"


def render(html: Path) -> Path:
    html = html.resolve()
    m = re.search(r"<!--\s*size:\s*(\d+)x(\d+)\s*-->", html.read_text(encoding="utf-8"))
    if not m:
        sys.exit(f"{html}: немає рядка <!-- size: WxH -->")
    w, h = m.groups()
    out = PUBLIC / html.relative_to(ROOT).with_suffix(".png")
    out.parent.mkdir(parents=True, exist_ok=True)
    subprocess.run([CHROME, "--headless=new", "--disable-gpu", "--hide-scrollbars", "--force-device-scale-factor=2",
                    f"--window-size={w},{h}", f"--screenshot={out}", "--default-background-color=FFFFFFFF",
                    html.as_uri()], check=True, capture_output=True, timeout=60)
    return out


if __name__ == "__main__":
    for arg in sys.argv[1:]:
        print(render(Path(arg)))
