"""Генератор анотованих скріншотів (HTML+CSS): координати беруться зі скріншота, масштабуються й обрізаються.
Використання: from shot import build; build(path, raw, crop, scale, marks, legend)"""
from pathlib import Path

COL = {"a": "", "b": " b", "g": " g"}


def build(out: Path, raw: str, crop, scale: float, marks, legend, src_size=(1356, 848)):
    x0, y0, x1, y1 = crop
    w, h = round((x1 - x0) * scale), round((y1 - y0) * scale)
    bw, bh = round(src_size[0] * scale), round(src_size[1] * scale)
    m_html = []
    for i, (x, y, mw, mh, color, badge) in enumerate(marks, 1):
        left, top = round((x - x0) * scale), round((y - y0) * scale)
        pos = {"tl": "", "tr": "left:auto;right:-14px;", "tc": "left:50%;margin-left:-14px;"}[badge]
        m_html.append(
            f'<div class="mark{COL[color]}" style="left:{left}px;top:{top}px;width:{round(mw * scale)}px;height:{round(mh * scale)}px">'
            f'<i style="{pos}">{i}</i></div>'
        )
    leg = "".join(
        f'<li><b class="n{COL[c]}">{i}</b><span>{t}</span></li>' for i, (c, t) in enumerate(legend, 1)
    )
    total_h = h + 40 + 20 + len(legend) * 40
    html = f'''<!-- size: {w + 56}x{total_h} -->
<!DOCTYPE html>
<html lang="uk"><head><meta charset="UTF-8"><link rel="stylesheet" href="../../_shot.css"></head>
<body>
  <div class="shot" style="width:{w}px;height:{h}px;background-image:url({raw});background-size:{bw}px {bh}px;background-position:-{round(x0 * scale)}px -{round(y0 * scale)}px;">
    {''.join(m_html)}
  </div>
  <ul class="legend2">{leg}</ul>
</body></html>
'''
    out.write_text(html, encoding="utf-8")
