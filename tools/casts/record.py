#!/usr/bin/env python3
"""Детермінований запис терміналу у asciicast v2.

Сценарій (`*.scn`) виконується у справжньому bash у ізольованому HOME.
Кожна видима команда друкується символ за символом (readline виводить
її сам), вивід береться з реальної програми, час — віртуальний, тому
повторний запис дає той самий файл.

Синтаксис сценарію:
    @sandbox dev-notes|empty    початковий стан HOME (обов'язково першим)
    @size 100x26                розмір терміналу (колонки x рядки); 100xauto — висота за виводом
    @title Назва                запис у заголовок cast
    @pause 1.2                  пауза у секундах
    @keys q                     натиснути клавіші (\\r, \\x03 тощо) без позначки
    $ git status                видима команда (стає позначкою-розділом)
    $& echo "x                 команда без повернення prompt (незакриті лапки)
    % export X=1                прихована команда (не потрапляє у запис)
    $~ cd cs                    набір без Enter (далі @keys \\t, @keys \\r)
    @mark Назва                 позначка-розділ у плеєрі
    @date 2026-03-02T10:05:00   фіксує дату наступних комітів (детерміновані хеші)
    @git-user                   прихована конфігурація user.name/email, main, GIT_PAGER=cat
    @panel                      додатково зберегти знімки стану проєкту (NN-name.state.json)
                                для панелі файлів поруч із плеєром (файли, статуси Git, коміти)
    # текст                     коментар сценарію (ігнорується)

Для інших курсів (типово не потрібні):
    @image kostyl-dotnet-casts  інший Docker-образ (без faketime: час і дати справжні)
    @timeout 180                скільки секунд чекати завершення команди
    @sandbox copy               порожній HOME, файли додає @copy
    @copy <шлях у репозиторії> <куди в HOME>   копія папки без bin/obj
    @cd <шлях у HOME>           прихований перехід перед початком запису

Запуск:
    python3 tools/casts/record.py tools/casts/<шлях>/NN-name.scn
Результат: public/casts/<шлях>/NN-name.cast
"""
from __future__ import annotations

import calendar
import codecs
import json
import os
import pty
import random
import re
import select
import shutil
import signal
import struct
import fcntl
import termios
import sys
import tempfile
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
SRC_ROOT = ROOT / "tools" / "casts"
OUT_ROOT = ROOT / "public" / "casts"
SAMPLE = ROOT / "samples" / "tools" / "git" / "dev-notes"

IMAGE = "kostyl-git-casts"
MARK = b"\x1b]777;P\x07"
PS1 = (
    r"\[\e[32m\]iryna\[\e[0m\]:\[\e[34m\]\w\[\e[0m\]\$ "
    r"\[\e]777;P\a\]"
)


SUBCOMMAND_TOOLS = {"git", "docker", "gh", "npm", "pnpm", "kubectl", "dotnet", "uv"}


def style_map(cmd: str) -> list[str]:
    """Колір кожного символу введеної команди (як підсвітка синтаксису в shell)."""
    styles = [""] * len(cmd)
    i, word_no, first = 0, 0, ""
    n = len(cmd)
    while i < n:
        if cmd[i].isspace():
            i += 1
            continue
        start = i
        quote = ""
        while i < n and (quote or not cmd[i].isspace()):
            c = cmd[i]
            if quote:
                if c == quote:
                    quote = ""
            elif c in "\"'":
                quote = c
            i += 1
        word = cmd[start:i]
        if word_no == 0:
            style, first = "1;36", word
        elif word_no == 1 and first in SUBCOMMAND_TOOLS and not word.startswith("-"):
            style = "1;36"
        elif word in ("|", ">", ">>", "<", "&&", "||", ";", "2>"):
            style = "31"
        elif word.startswith("-"):
            style = "33"
        elif word.startswith(("\"", "'")):
            style = "32"
        elif word.startswith("$"):
            style = "35"
        else:
            style = ""
        for k in range(start, i):
            styles[k] = style
        word_no += 1
    return styles


def set_winsize(fd: int, cols: int, rows: int) -> None:
    fcntl.ioctl(fd, termios.TIOCSWINSZ, struct.pack("HHHH", rows, cols, 0, 0))


SNAP_SCRIPT = r"""
cd /home/iryna/projects/dev-notes 2>/dev/null || exit 0
export GIT_OPTIONAL_LOCKS=0
echo @@FILES
find . -path ./.git -prune -o -type f -print | sed 's|^\./||' | sort | while IFS= read -r f; do
  echo "$(sha1sum "$f" | cut -c1-8) $f"
done
echo @@STATUS
git -c core.quotepath=off status --porcelain=v1 -uall --ignored 2>/dev/null
echo @@HEAD
git rev-parse --abbrev-ref HEAD 2>/dev/null
git rev-parse --short HEAD 2>/dev/null
echo @@LOG
git -c core.quotepath=off log --all --format='%h%x09%s%x09%D' -n 12 2>/dev/null
echo @@ANC
git rev-list --abbrev-commit HEAD 2>/dev/null
echo @@END
"""


def parse_snapshot(raw: str) -> dict:
    sec, parts = "", {"FILES": [], "STATUS": [], "HEAD": [], "LOG": [], "ANC": []}
    for ln in raw.splitlines():
        if ln.startswith("@@"):
            sec = ln[2:]
            continue
        if sec in parts and ln.strip():
            parts[sec].append(ln)
    status = {}
    for ln in parts["STATUS"]:
        xy, path = ln[:2], ln[3:]
        status[path] = xy
    files = []
    seen = set()
    for ln in parts["FILES"]:
        h, path = ln.split(" ", 1)
        files.append({"p": path, "h": h, "s": status.get(path, "")})
        seen.add(path)
    for path, xy in status.items():
        if path not in seen and not path.endswith("/"):
            files.append({"p": path, "h": "", "s": xy})
    files.sort(key=lambda f: f["p"])
    head = parts["HEAD"]
    log = []
    for ln in parts["LOG"]:
        h, subj, refs = (ln.split("\t") + ["", ""])[:3]
        log.append({"h": h, "s": subj, "r": [r.strip() for r in refs.split(",") if r.strip()],
                    "a": h in parts["ANC"]})
    return {
        "branch": head[0] if head else "",
        "head": head[1] if len(head) > 1 else "",
        "files": files,
        "log": log,
    }


class Session:
    def __init__(self, home: Path, cols: int, rows: int, seed: int, image: str = IMAGE, timeout: float = 30):
        self.home = home
        self.timeout = timeout
        faketime = image == IMAGE
        self.snaps: list[dict] = []
        self.panel = False
        self.dirty = False
        self.cols, self.rows = cols, rows
        self.rng = random.Random(seed)
        self.t = 0.0
        self.events: list[list] = []
        self.buf = b""
        self.pending = b""
        # шматок виводу може обірватися посередині багатобайтового символу
        self.utf8 = codecs.getincrementaldecoder("utf-8")("replace")
        (home / ".inputrc").write_text("set enable-bracketed-paste off\nset bell-style none\n")
        # як у стандартному .bashrc Ubuntu/Debian: кольори для ls і grep через псевдоніми
        (home / ".bashrc").write_text(
            "alias ls='ls --color=auto'\nalias grep='grep --color=auto'\n" + "PS1='" + PS1 + "'\n")
        env_args = {
            "TERM": "xterm-256color",
            "LANG": "C.UTF-8",
            "LC_ALL": "C.UTF-8",
            "INPUTRC": "/home/iryna/.inputrc",
            "GIT_CONFIG_NOSYSTEM": "1",
            "GIT_TERMINAL_PROMPT": "0",
            "LESS": "FRX",
            "HISTFILE": "/dev/null",
            "LD_PRELOAD": "/usr/lib/faketime/libfaketimeMT.so.1",
            "FAKETIME": "@2026-03-02 10:00:00",
            "FAKETIME_NO_CACHE": "1",
            "COLUMNS": str(cols),
            "LINES": str(rows),
        }
        # Домашня папка — tmpfs усередині контейнера (нативна для Linux, чутлива до регістру);
        # файли з хоста лише копіюються як початковий стан (bind-mount macOS регістронечутливий).
        preload, fake = env_args.pop("LD_PRELOAD"), env_args.pop("FAKETIME")
        env_args.pop("FAKETIME_NO_CACHE", None)
        prefix = f"env LD_PRELOAD={preload} FAKETIME='{fake}' FAKETIME_NO_CACHE=1 " if faketime else ""
        launch = f"cp -a /seed/. /home/iryna/ && exec {prefix}bash --noprofile --rcfile /home/iryna/.bashrc -i"
        self.name = f"cast-{os.getpid()}"
        cmd = ["docker", "run", "--rm", "-it", "--name", self.name, "-u", "1000:1000",
               "--tmpfs", "/home/iryna:rw,exec,uid=1000,gid=1000,mode=0755",
               "-v", f"{home}:/seed:ro", "-w", "/home/iryna"]
        for k, v in env_args.items():
            cmd += ["-e", f"{k}={v}"]
        if image != IMAGE:
            cmd[2:2] = ["-v", "kostyl-nuget:/nuget"]
        cmd += [image, "bash", "-c", launch]
        pid, fd = pty.fork()
        if pid == 0:
            set_winsize(0, cols, rows)
            os.execvp("docker", cmd)
        self.pid, self.fd = pid, fd
        set_winsize(fd, cols, rows)
        self.read_until_prompt(emit=False, timeout=90)

    def sanitize(self, data: bytes) -> str:
        """Прибирає службовий маркер, навіть якщо він розірваний між читаннями."""
        data = self.pending + data
        self.pending = b""
        data = data.replace(MARK, b"")
        for n in range(len(MARK) - 1, 0, -1):
            if data.endswith(MARK[:n]):
                self.pending = data[-n:]
                data = data[:-n]
                break
        text = self.utf8.decode(data)
        return text.replace(str(self.home), "/home/iryna")

    def read_until_prompt(self, emit: bool, step: float = 0.04, timeout: float | None = None) -> bytes:
        """Читає вивід до маркера підказки. Повертає все прочитане."""
        collected = b""
        deadline = time.time() + (timeout or self.timeout)
        while time.time() < deadline:
            r, _, _ = select.select([self.fd], [], [], 0.2)
            if not r:
                continue
            try:
                chunk = os.read(self.fd, 65536)
            except OSError:
                break
            if not chunk:
                break
            collected += chunk
            if emit:
                self.t += step
                self.events.append([round(self.t, 4), "o", self.sanitize(chunk)])
            if MARK in collected:
                # дочитати залишок, що міг прийти разом із маркером
                time.sleep(0.03)
                r, _, _ = select.select([self.fd], [], [], 0)
                if r:
                    extra = os.read(self.fd, 65536)
                    collected += extra
                    if emit:
                        self.events.append([round(self.t + 0.01, 4), "o", self.sanitize(extra)])
                break
        return collected

    def type_text(self, text: str) -> None:
        styles = style_map(text)
        current = ""
        for idx, ch in enumerate(text):
            os.write(self.fd, ch.encode())
            self.t += self.rng.uniform(0.045, 0.11)
            if ch == " ":
                self.t += self.rng.uniform(0.0, 0.05)
            r, _, _ = select.select([self.fd], [], [], 0.3)
            if not r:
                continue
            echo = os.read(self.fd, 4096)
            if echo == ch.encode():
                want = styles[idx]
                out = ""
                if want != current:
                    out += "\x1b[0m" + (f"\x1b[{want}m" if want else "")
                    current = want
                out += ch
            else:
                out = self.sanitize(echo)
            self.events.append([round(self.t, 4), "o", out])
        if current:
            self.events.append([round(self.t, 4), "o", "\x1b[0m"])

    def command(self, cmd: str, marker: bool = True) -> None:
        if self.dirty:
            self.snapshot()
        if marker:
            self.events.append([round(self.t, 4), "m", cmd])
        self.t += 0.35
        self.type_text(cmd)
        self.t += self.rng.uniform(0.35, 0.6)
        os.write(self.fd, b"\r")
        self.read_until_prompt(emit=True)
        self.snapshot()
        self.t += 0.9

    def command_nowait(self, cmd: str) -> None:
        """Команда, після якої shell НЕ повертає prompt (незакриті лапки, питання)."""
        self.events.append([round(self.t, 4), "m", cmd])
        self.t += 0.35
        self.type_text(cmd)
        self.t += self.rng.uniform(0.35, 0.6)
        os.write(self.fd, b"\r")
        r, _, _ = select.select([self.fd], [], [], 1.0)
        while r:
            chunk = os.read(self.fd, 65536)
            self.t += 0.04
            self.events.append([round(self.t, 4), "o", self.sanitize(chunk)])
            r, _, _ = select.select([self.fd], [], [], 0.5)
        self.snapshot()
        self.t += 0.9

    def partial(self, text: str) -> None:
        """Набір без Enter (для Tab-доповнення, історії): рядок лишається у readline."""
        self.t += 0.3
        self.type_text(text)
        self.t += 0.35

    def mark(self, label: str) -> None:
        self.events.append([round(self.t, 4), "m", label])

    def hidden(self, cmd: str) -> None:
        os.write(self.fd, cmd.encode() + b"\r")
        raw = self.read_until_prompt(emit=False)
        # відновити поточну підказку у записі (cwd міг змінитись)
        tail = raw.rsplit(b"\r\n", 1)[-1]
        self.events.append([round(self.t, 4), "o", "\r\x1b[K" + self.sanitize(tail)])
        self.dirty = True

    def keys(self, seq: str) -> None:
        data = seq.encode().decode("unicode_escape").encode("latin-1")
        os.write(self.fd, data)
        self.t += 0.2
        r, _, _ = select.select([self.fd], [], [], 0.6)
        while r:
            chunk = os.read(self.fd, 65536)
            self.events.append([round(self.t, 4), "o", self.sanitize(chunk)])
            self.t += 0.04
            r, _, _ = select.select([self.fd], [], [], 0.3)
            if MARK in chunk:
                break
        self.snapshot()
        self.t += 0.5

    def snapshot(self) -> None:
        """Знімок стану проєкту на поточний момент запису (для панелі файлів)."""
        if not self.panel:
            return
        import subprocess
        self.dirty = False
        res = subprocess.run(
            ["docker", "exec", "-u", "1000:1000", "-e", "HOME=/home/iryna", self.name, "sh", "-c", SNAP_SCRIPT],
            capture_output=True, text=True)
        snap = parse_snapshot(res.stdout)
        snap["t"] = round(self.t, 4)
        if self.snaps:
            prev = {k: v for k, v in self.snaps[-1].items() if k != "t"}
            if prev == {k: v for k, v in snap.items() if k != "t"}:
                return
            if self.snaps[-1]["t"] == snap["t"]:
                self.snaps.pop()
        self.snaps.append(snap)

    def close(self) -> None:
        import subprocess
        subprocess.run(["docker", "kill", self.name], capture_output=True)
        try:
            os.kill(self.pid, signal.SIGKILL)
            os.waitpid(self.pid, 0)
        except OSError:
            pass


def build_sandbox(kind: str, root: Path) -> Path:
    home = root / "home"
    (home / "projects").mkdir(parents=True)
    if kind == "dev-notes":
        shutil.copytree(SAMPLE, home / "projects" / "dev-notes")
        shutil.rmtree(home / "projects" / "dev-notes" / ".git", ignore_errors=True)
        for junk in (home / "projects" / "dev-notes").rglob(".DS_Store"):
            junk.unlink()
        # libfaketime зсуває і дати файлів: компенсуємо різницю «реальний час - фальшивий старт»
        offset = time.time() - calendar.timegm((2026, 3, 2, 10, 0, 0))
        fixed = calendar.timegm((2026, 2, 20, 9, 0, 30)) + offset
        for p in [home, home / "projects", *(home / "projects" / "dev-notes").rglob("*"),
                  home / "projects" / "dev-notes"]:
            os.utime(p, (fixed, fixed))
    elif kind not in ("empty", "copy"):
        sys.exit(f"невідомий sandbox: {kind}")
    return home


def subprocess_cleanup() -> None:
    pass


def run(scn: Path) -> Path:
    rel = scn.relative_to(SRC_ROOT).with_suffix(".cast")
    out = OUT_ROOT / rel
    out.parent.mkdir(parents=True, exist_ok=True)

    cols, rows, title, sandbox = 100, 26, scn.stem, "empty"
    auto_rows = False
    image, timeout, copies, start_dir = IMAGE, 30.0, [], ""
    lines = scn.read_text(encoding="utf-8").splitlines()
    for ln in lines:
        if ln.startswith("@size "):
            c, r = ln[6:].strip().split("x")
            cols = int(c)
            auto_rows = r == "auto"
            rows = 40 if auto_rows else int(r)
        elif ln.startswith("@title "):
            title = ln[7:].strip()
        elif ln.startswith("@sandbox "):
            sandbox = ln[9:].strip()
        elif ln.startswith("@image "):
            image = ln[7:].strip()
        elif ln.startswith("@timeout "):
            timeout = float(ln[9:])
        elif ln.startswith("@copy "):
            copies.append(ln[6:].split())
        elif ln.startswith("@cd "):
            start_dir = ln[4:].strip()

    tmp = Path(tempfile.mkdtemp(prefix="cast-")).resolve()
    try:
        home = build_sandbox(sandbox, tmp)
        for src, dest in copies:
            shutil.copytree(ROOT / src, home / dest, dirs_exist_ok=True,
                            ignore=shutil.ignore_patterns("bin", "obj", ".DS_Store"))
        s = Session(home, cols, rows, seed=7, image=image, timeout=timeout)

        s.rng = random.Random(sum(map(ord, str(rel))))
        s.panel = any(ln.strip() == "@panel" for ln in lines)
        if sandbox == "dev-notes":
            s.hidden("cd ~/projects/dev-notes")
        if start_dir:
            s.hidden(f"cd ~/{start_dir}")
        s.t = 0.0
        s.snapshot()
        s.t = 0.4
        for ln in lines:
            if not ln.strip() or ln.startswith("#") or ln.startswith(("@sandbox", "@size", "@title", "@panel", "@image", "@timeout", "@copy", "@cd")):
                continue
            if ln.startswith("@pause "):
                s.t += float(ln[7:])
            elif ln.startswith("@keys "):
                s.keys(ln[6:])
            elif ln.startswith("% "):
                s.hidden(ln[2:])
            elif ln.startswith("$~ "):
                s.partial(ln[3:])
            elif ln.startswith("@mark "):
                s.mark(ln[6:])
            elif ln.startswith("@date "):
                d = ln[6:].strip()
                s.hidden(f"export GIT_AUTHOR_DATE='{d}' GIT_COMMITTER_DATE='{d}'")
            elif ln.startswith("@git-user"):
                for c in ("git config --global user.name 'Iryna Shevchenko'",
                          "git config --global user.email 'iryna@example.com'",
                          "git config --global init.defaultBranch main",
                          "export GIT_PAGER=cat"):
                    s.hidden(c)
            elif ln.startswith("$& "):
                s.command_nowait(ln[3:])
            elif ln.startswith("$ "):
                s.command(ln[2:])
            else:
                sys.exit(f"{scn}: невідомий рядок: {ln!r}")
        s.t += 1.5
        if s.dirty:
            s.snapshot()
        s.close()
        subprocess_cleanup()
    finally:
        shutil.rmtree(tmp, ignore_errors=True)

    if auto_rows:
        # висота за кількістю рядків виводу (сценарії без clear і без прокрутки)
        text = "".join(e[2] for e in s.events if e[1] == "o")
        rows = max(min(text.count("\n") + 2, 40), 8)
    header = {
        "version": 2,
        "width": cols,
        "height": rows,
        "timestamp": 1798000000,
        "title": title,
        "env": {"SHELL": "/bin/bash", "TERM": "xterm-256color"},
    }
    with out.open("w", encoding="utf-8") as f:
        f.write(json.dumps(header, ensure_ascii=False) + "\n")
        for ev in s.events:
            f.write(json.dumps(ev, ensure_ascii=False) + "\n")
    if s.panel:
        if len(s.snaps) > 1 and s.snaps[1]["t"] < 0.5:
            s.snaps.pop(0)  # знімок до прихованої підготовки не потрібен
        state = out.with_suffix(".state.json")
        state.write_text(json.dumps({"snaps": s.snaps}, ensure_ascii=False), encoding="utf-8")
        print(f"{state.relative_to(ROOT)}  ({len(s.snaps)} знімків)")
    print(f"{out.relative_to(ROOT)}  ({len(s.events)} подій, {s.t:.1f} с)")
    return out


if __name__ == "__main__":
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    for arg in sys.argv[1:]:
        run(Path(arg).resolve())
