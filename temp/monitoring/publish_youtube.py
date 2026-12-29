"""Викладає ролики модуля моніторингу на YouTube (Unlisted) і ставить ::youtube-video у лекції.
python3 temp/monitoring/publish_youtube.py [--apply] [--limit N]. Повторний запуск пропускає вже викладене."""
import json, re, shutil, sys, urllib.error
from pathlib import Path

repo = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(repo / "tools/youtube"))
import youtube as yt

apply = "--apply" in sys.argv
limit = int(sys.argv[sys.argv.index("--limit") + 1]) if "--limit" in sys.argv else 100
SLOT = re.compile(r"^<!-- YOUTUBE: tools/screencasts/(monitoring-[\w-]+) — «(.+)» -->$", re.M)
NOTE = re.compile(r"^<!-- YOUTUBE: під час викладення.*?-->\n\n?", re.M | re.S)
CREDIT = ("This audio was created with Boson AI's Higgs Audio — https://www.boson.ai/higgs-audio\n"
          "Голос згенеровано ШІ. Джерело голосу: speech-uk/opentts-mykyta (Apache-2.0).")

state = json.loads(yt.STATE.read_text())
done, stopped = 0, False
for md in sorted((repo / "content/01.csharp/11.aspnet/13.monitoring").glob("*.md")):
    article = md.stem.split(".", 1)[1]
    lecture = yt.lecture_title(md.read_text())
    for name, video in SLOT.findall(md.read_text()):
        short = name.removeprefix("monitoring-")
        out = repo / "tools/screencasts" / name / "out"
        mp4, poster = out / f"{name}.mp4", out / f"{name}-poster.jpg"
        assert mp4.exists() and poster.exists(), name
        key = f"/videos/csharp/aspnet/monitoring/{article}/{short}.mp4"
        title = f"{lecture} — {video}"
        if len(title) > 95:
            title = f"{lecture.split(':')[0]} — {video}"
        title = yt.clean(title, 95)
        if not apply:
            print(f"{short:28} {title}")
            continue
        if key not in state:
            if stopped or done >= limit:
                continue
            try:
                state[key] = yt.upload(mp4, title, f"Відео до лекції «{lecture}» на kostyl.dev\n\n{CREDIT}")
            except urllib.error.URLError as e:
                detail = e.read().decode(errors="replace")[:600] if isinstance(e, urllib.error.HTTPError) else e.reason
                print("Зупинка на", short, getattr(e, "code", ""), detail)
                stopped = True
                continue
            yt.STATE.write_text(json.dumps(state, ensure_ascii=False, indent=2) + "\n")
            done += 1
            print(f"[{done}] {short} -> {state[key]}", flush=True)
        url = f"/images/csharp/aspnet/monitoring/{article}/{short}-poster.jpg"
        target = repo / "public" / url.lstrip("/")
        target.parent.mkdir(parents=True, exist_ok=True)
        if not target.exists():
            shutil.copy(poster, target)
        text = md.read_text()
        slot = f"<!-- YOUTUBE: tools/screencasts/{name} — «{video}» -->"
        md.write_text(text.replace(slot, yt.component(state[key], url, title), 1))
    text = md.read_text()
    if apply and not SLOT.search(text):
        md.write_text(NOTE.sub("", text))
print("викладено:", done, "| залишилось місць:",
      sum(len(SLOT.findall(p.read_text())) for p in (repo / "content/01.csharp/11.aspnet/13.monitoring").glob("*.md")))
