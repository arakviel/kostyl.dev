#!/usr/bin/env python3
"""Upload lesson videos to YouTube (Unlisted) and put ::youtube-video into the lectures.

Setup and usage: tools/youtube/README.md. Standard library only.
"""
import argparse
import collections
import http.server
import json
import os
import re
import secrets
import sys
import urllib.error
import urllib.parse
import urllib.request
import webbrowser
from pathlib import Path

REPO = Path(__file__).resolve().parents[2]
CONFIG = Path(os.environ.get("KOSTYL_YT_CONFIG", Path.home() / ".config/kostyl-youtube"))
STATE = Path(__file__).resolve().parent / "videos.json"
SCOPE = "https://www.googleapis.com/auth/youtube.upload"
UPLOAD = "https://www.googleapis.com/upload/youtube/v3/videos?uploadType=resumable&part=snippet,status"

BLOCK = re.compile(r"^<video\b[^>]*>(?:(?!<video).)*?</video>", re.S | re.M)
SOURCE = re.compile(r'src="(/videos/[^"]+\.mp4)"')
POSTER = re.compile(r'poster="([^"]+)"')
ZOOM = re.compile(r'^::zoom-video\{src="(/videos/[^"]+)"[^}]*\}\s*?\n::$', re.M)


# ---------- OAuth (installed app, loopback redirect) ----------

def client():
    path = CONFIG / "client_secret.json"
    if not path.exists():
        sys.exit(f"Немає {path}. Інструкція: tools/youtube/README.md")
    return json.loads(path.read_text())["installed"]


def post_form(url, data):
    with urllib.request.urlopen(url, urllib.parse.urlencode(data).encode()) as r:
        return json.load(r)


def save_token(token):
    CONFIG.mkdir(parents=True, exist_ok=True)
    path = CONFIG / "token.json"
    path.touch(mode=0o600)
    path.write_text(json.dumps(token))


def login():
    app, state, result = client(), secrets.token_urlsafe(16), {}

    class Handler(http.server.BaseHTTPRequestHandler):
        def do_GET(self):
            query = urllib.parse.parse_qs(urllib.parse.urlparse(self.path).query)
            if query.get("state") == [state]:
                result.update({k: v[0] for k, v in query.items()})
            self.send_response(200)
            self.send_header("Content-Type", "text/plain; charset=utf-8")
            self.end_headers()
            self.wfile.write("Готово, вкладку можна закрити.".encode())

        def log_message(self, *args):
            pass

    server = http.server.HTTPServer(("127.0.0.1", 0), Handler)
    redirect = f"http://127.0.0.1:{server.server_port}"
    url = "https://accounts.google.com/o/oauth2/v2/auth?" + urllib.parse.urlencode({
        "client_id": app["client_id"], "redirect_uri": redirect, "response_type": "code",
        "scope": SCOPE, "access_type": "offline", "prompt": "consent", "state": state})
    print("Відкрийте в браузері, якщо він не відкрився сам:\n" + url)
    webbrowser.open(url)
    while not result:
        server.handle_request()
    if "code" not in result:
        sys.exit(f"Вхід не вдався: {result.get('error')}")
    save_token(post_form("https://oauth2.googleapis.com/token", {
        "client_id": app["client_id"], "client_secret": app["client_secret"], "code": result["code"],
        "redirect_uri": redirect, "grant_type": "authorization_code"}))
    print("Вхід виконано.")


def access_token():
    if not (CONFIG / "token.json").exists():
        login()
    app, token = client(), json.loads((CONFIG / "token.json").read_text())
    try:
        return post_form("https://oauth2.googleapis.com/token", {
            "client_id": app["client_id"], "client_secret": app["client_secret"],
            "refresh_token": token["refresh_token"], "grant_type": "refresh_token"})["access_token"]
    except urllib.error.HTTPError as e:
        sys.exit(f"Токен не оновився ({e.code}). Виконайте: python3 tools/youtube/youtube.py login")


# ---------- upload ----------

def clean(text, limit):
    """YouTube rejects < and > in titles and descriptions."""
    return text.replace("<", "‹").replace(">", "›")[:limit]


def upload(path, title, description):
    data = Path(path).read_bytes()
    auth = {"Authorization": f"Bearer {access_token()}"}
    meta = json.dumps({
        "snippet": {"title": clean(title, 100), "description": clean(description, 4900), "categoryId": "27"},
        "status": {"privacyStatus": "unlisted", "embeddable": True, "selfDeclaredMadeForKids": False},
    }).encode()
    start = urllib.request.Request(UPLOAD, meta, {
        **auth, "Content-Type": "application/json; charset=UTF-8",
        "X-Upload-Content-Length": str(len(data)), "X-Upload-Content-Type": "video/mp4"})
    with urllib.request.urlopen(start) as r:
        session = r.headers["Location"]
    put = urllib.request.Request(session, data, {**auth, "Content-Type": "video/mp4"}, method="PUT")
    with urllib.request.urlopen(put) as r:
        video = json.load(r)
    if video["status"]["privacyStatus"] != "unlisted":
        print(f"УВАГА: {video['id']} має статус {video['status']['privacyStatus']}, перевірте в Studio")
    return video["id"]


# ---------- lectures ----------

def lecture_title(text):
    m = re.search(r'^title:\s*["\']?(.*?)["\']?\s*$', text, re.M)
    return m.group(1) if m else "Лекція"


def attr(text):
    return text.replace('"', "'")


def component(video_id, poster, title):
    poster_attr = f' poster="{poster}"' if poster else ""
    return f'::youtube-video{{id="{video_id}"{poster_attr} title="{attr(title)}"}}\n::'


def plain(markdown):
    """Heading text without markdown, MDC attributes or characters that break the component."""
    text = re.sub(r"\[([^\]]*)\]\([^)]*\)", r"\1", markdown)
    text = re.sub(r":[a-z-]+\{[^}]*\}|\{[^}]*\}", "", text)
    return re.sub(r"[`*{}\\]|^\d+(\.\d+)*\.?\s+", "", text).strip()


def heading_before(text, pos):
    """Last ##/###/#### heading above pos, ignoring fenced code."""
    prose = re.sub(r"^[ \t]*(```+|~~~+).*?^[ \t]*\1[ \t]*$", "", text[:pos], flags=re.S | re.M)
    found = re.findall(r"^#{2,4}\s+(.+)$", prose, re.M)
    return plain(found[-1]) if found else ""


def fit(lecture, section):
    """«Lecture: section» within YouTube's 100 characters."""
    if not section:
        return lecture[:100]
    full = f"{lecture}: {section}"
    if len(full) <= 100:
        return full
    return f"{lecture.split(':')[0]}: {section}"[:100]


def references():
    """mp4 url -> (title, [lecture files])"""
    found, used = {}, collections.Counter()
    for md in sorted((REPO / "content").rglob("*.md")):
        text = md.read_text(encoding="utf-8")
        blocks = [(b, SOURCE.search(b.group(0))) for b in BLOCK.finditer(text)]
        found_urls = [(b, m.group(1)) for b, m in blocks if m]
        found_urls += [(b, b.group(1) + ".mp4") for b in ZOOM.finditer(text)]
        for block, url in sorted(found_urls, key=lambda pair: pair[0].start()):
            if url not in found:
                title = clean(fit(plain(lecture_title(text)), heading_before(text, block.start())), 95)
                used[title] += 1
                if used[title] > 1:
                    title = f"{title} ({used[title]})"
                found[url] = (title, [])
            if md not in found[url][1]:
                found[url][1].append(md)
    return found


def replace_in(md, url, video_id, title):
    def swap(m):
        src = SOURCE.search(m.group(0))
        if not src or src.group(1) != url:
            return m.group(0)
        poster = POSTER.search(m.group(0))
        return component(video_id, poster.group(1) if poster else "", title)

    def swap_zoom(m):
        if m.group(1) + ".mp4" != url:
            return m.group(0)
        poster = m.group(1) + ".png"
        return component(video_id, poster if (REPO / "public" / poster.lstrip("/")).exists() else "", title)

    text = BLOCK.sub(swap, md.read_text(encoding="utf-8"))
    md.write_text(ZOOM.sub(swap_zoom, text), encoding="utf-8")


def migrate(apply, limit, only):
    state = json.loads(STATE.read_text()) if STATE.exists() else {}
    refs = {u: v for u, v in references().items() if only in u}
    missing = [u for u in refs if u not in state and not (REPO / "public" / u.lstrip("/")).exists()]
    todo = [u for u in refs if u not in state and u not in missing]
    print(f"відео в лекціях: {len(refs)}, завантажити: {len(todo)}, вже на YouTube: "
          f"{sum(u in state for u in refs)}, файлу немає: {len(missing)}")
    for url in missing:
        print(f"  немає файлу: {url}  ({refs[url][1][0].relative_to(REPO)})")
    if not apply:
        for url in todo[:limit]:
            print(f"  {url}  ->  {clean(refs[url][0], 100)}")
        print("Це перегляд. Для завантаження додайте --apply.")
        return
    done = 0
    for url, (title, files) in refs.items():
        if url not in state:
            if url in missing or done >= limit:
                continue
            try:
                state[url] = upload(REPO / "public" / url.lstrip("/"), title,
                                    f"Відео до лекції «{lecture_title(files[0].read_text(encoding='utf-8'))}» на kostyl.dev")
            except urllib.error.URLError as e:
                detail = e.read().decode(errors="replace")[:600] if isinstance(e, urllib.error.HTTPError) else e.reason
                print(f"Зупинка на {url}: {getattr(e, 'code', '')} {detail}")
                break
            STATE.write_text(json.dumps(state, ensure_ascii=False, indent=2) + "\n")
            done += 1
            print(f"[{done}] {url} -> {state[url]}")
        for md in files:
            replace_in(md, url, state[url], title)
    print(f"завантажено: {done}. Файли в public/ не видалялися.")


def main():
    ap = argparse.ArgumentParser(description=__doc__)
    sub = ap.add_subparsers(dest="cmd", required=True)
    sub.add_parser("login")
    one = sub.add_parser("upload")
    one.add_argument("file")
    one.add_argument("--title", required=True)
    one.add_argument("--description", default="")
    many = sub.add_parser("migrate")
    many.add_argument("--apply", action="store_true")
    many.add_argument("--limit", type=int, default=20)
    many.add_argument("--only", default="", help="частина шляху, напр. /videos/python-core/")
    args = ap.parse_args()
    if args.cmd == "login":
        login()
    elif args.cmd == "upload":
        print(upload(args.file, args.title, args.description))
    else:
        migrate(args.apply, args.limit, args.only)


if __name__ == "__main__":
    main()
