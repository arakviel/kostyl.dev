#!/usr/bin/env bash
set -euo pipefail

# Детерміновані сценарії для Модуля 3 (Remotes), Модуля 4 (Branches/Merge), Модуля 5 (Conflicts/Recovery).
# Використовує локальний bare origin.git без мережі й не змінює ~/.gitconfig.

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
SAMPLE_SRC="$SCRIPT_DIR/../dev-notes"
OUT_DIR="$SCRIPT_DIR/../outputs"
mkdir -p "$OUT_DIR"

WORK="$(mktemp -d "${TMPDIR:-/tmp}/dev-notes-m3m5.XXXXXX")"
trap 'rm -rf "$WORK"' EXIT

export HOME="$WORK/home"
export GIT_CONFIG_NOSYSTEM=1
export LC_ALL=C.UTF-8
export GIT_AUTHOR_NAME="Iryna Bondar"
export GIT_AUTHOR_EMAIL="iryna@example.com"
export GIT_COMMITTER_NAME="Iryna Bondar"
export GIT_COMMITTER_EMAIL="iryna@example.com"

tick() {
  export GIT_AUTHOR_DATE="$1"
  export GIT_COMMITTER_DATE="$1"
}

mkdir -p "$HOME/projects" "$WORK/remotes"
git init --bare -b main "$WORK/remotes/dev-notes.git" > /dev/null
cp -R "$SAMPLE_SRC" "$HOME/projects/dev-notes"

cd "$HOME/projects/dev-notes"
git config --global init.defaultBranch main
git config --global user.name "Iryna Bondar"
git config --global user.email "iryna@example.com"
git init > /dev/null

cat <<'EOF' > .gitignore
.DS_Store
Thumbs.db
.vscode/
*.tmp
*.log
.env
EOF

cat <<'EOF' > README.md
# dev-notes

Static engineering blog built with HTML, CSS and vanilla JavaScript.

## How to run
Open `index.html` in a browser. No build step required.

## Pages
- `index.html` - home page and latest notes
- `articles.html` - full list with topic filters
- `about.html` - about the project
- `contacts.html` - contact details
EOF

tick "2026-12-01T10:00:00+02:00"
git add .
git commit -m "Add initial dev-notes static site" > /dev/null

{
  echo "=== Module 3: remote add, push, clone, fetch, pull ==="
  git remote add origin "$WORK/remotes/dev-notes.git"
  git remote -v
  git push -u origin main

  # Другий клон (ніби другий комп'ютер або колега)
  cd "$HOME/projects"
  git clone "$WORK/remotes/dev-notes.git" dev-notes-copy
  cd dev-notes-copy
  python3 - <<'PY'
from pathlib import Path
p = Path("about.html")
p.write_text(p.read_text(encoding="utf-8").replace("статичний сайт", "статичний вебжурнал", 1), encoding="utf-8")
PY
  tick "2026-12-02T11:00:00+02:00"
  git add about.html
  git commit -m "Refine wording on about page"
  git push

  # fetch vs pull у першій копії
  cd "$HOME/projects/dev-notes"
  git fetch origin
  git status
  git log --oneline HEAD..origin/main
  git pull
  git log --oneline --decorate
  git log --oneline -- about.html

  echo "=== Module 4: branch, switch, diff main...branch, local merge ==="
  git switch -c fix-mobile-nav
  git branch
  python3 - <<'PY'
from pathlib import Path
p = Path("css/style.css")
p.write_text(p.read_text(encoding="utf-8").replace("padding: 12px 20px 18px;", "padding: 16px 20px 20px;\n    gap: 10px;", 1), encoding="utf-8")
PY
  tick "2026-12-03T09:30:00+02:00"
  git add css/style.css
  git commit -m "Improve mobile navigation spacing"
  git log --oneline main..fix-mobile-nav
  git diff main...fix-mobile-nav
  git push -u origin fix-mobile-nav

  # Локальний fast-forward merge та видалення гілки
  git switch main
  git merge fix-mobile-nav
  git branch -d fix-mobile-nav
  git push origin --delete fix-mobile-nav
  git push

  echo "=== Module 4: git stash demo ==="
  python3 - <<'PY'
from pathlib import Path
p = Path("contacts.html")
p.write_text(p.read_text(encoding="utf-8").replace("Контакти</h1>", "Контакти редакції</h1>", 1), encoding="utf-8")
PY
  git stash push -m "wip: contacts heading"
  git stash list
  git stash pop

  echo "=== Module 5: divergent history, rejected push, conflict ==="
  git config --global pull.rebase false
  # Синхронізуємо другу копію
  cd "$HOME/projects/dev-notes-copy"
  git pull > /dev/null

  # Зміна в першій копії (пушимо)
  cd "$HOME/projects/dev-notes"
  git restore contacts.html
  python3 - <<'PY'
from pathlib import Path
p = Path("index.html")
p.write_text(p.read_text(encoding="utf-8").replace("Контакти</a>", "Зв'язок</a>", 1), encoding="utf-8")
PY
  tick "2026-12-04T10:00:00+02:00"
  git add index.html
  git commit -m "Rename contacts link label"
  git push

  # Конфліктна зміна в другій копії (не робивши pull)
  cd "$HOME/projects/dev-notes-copy"
  python3 - <<'PY'
from pathlib import Path
p = Path("index.html")
p.write_text(p.read_text(encoding="utf-8").replace("Контакти</a>", "Написати нам</a>", 1), encoding="utf-8")
PY
  tick "2026-12-04T10:05:00+02:00"
  git add index.html
  git commit -m "Update contacts link label"
  git push 2>&1 || echo "exit=$?"
  git pull 2>&1 || echo "exit=$?"
  git status
  sed -n '14,24p' index.html

  # Розв'язуємо конфлікт
  python3 - <<'PY'
import re
from pathlib import Path
p = Path("index.html")
text = p.read_text(encoding="utf-8")
text = re.sub(r"<<<<<<< HEAD\n.*?\n=======\n(.*?)\n>>>>>>> [0-9a-f]+\n", r"\1\n", text, flags=re.S)
p.write_text(text, encoding="utf-8")
PY
  git add index.html
  git status
  tick "2026-12-04T10:15:00+02:00"
  git commit -m "Merge remote changes and keep second contacts label"
  git log --oneline --graph -6
  git push

  echo "=== Module 5: restore, revert, reset, reflog ==="
  python3 - <<'PY'
from pathlib import Path
p = Path("css/style.css")
p.write_text(p.read_text(encoding="utf-8").replace("--bg: #f8fafc;", "--bg: #ff00ff;", 1), encoding="utf-8")
PY
  git diff css/style.css
  git restore css/style.css
  git status --short

  # Revert поганого коміту
  python3 - <<'PY'
from pathlib import Path
p = Path("css/style.css")
p.write_text(p.read_text(encoding="utf-8").replace("--bg: #f8fafc;", "--bg: #111111;", 1), encoding="utf-8")
PY
  tick "2026-12-04T11:00:00+02:00"
  git add css/style.css
  git commit -m "Change background color to dark"
  BAD_HASH="$(git rev-parse --short HEAD)"
  git show --stat "$BAD_HASH"
  tick "2026-12-04T11:10:00+02:00"
  git revert --no-edit "$BAD_HASH"
  git log --oneline -4
  git reflog -5
} > "$OUT_DIR/m3m5-git.txt"

sed -i.bak \
  -e "s|$HOME|/home/iryna|g" \
  -e "s|$WORK/remotes/dev-notes.git|https://github.com/iryna-bondar/dev-notes.git|g" \
  "$OUT_DIR/m3m5-git.txt" && rm -f "$OUT_DIR/m3m5-git.txt.bak"
echo "Generated: $OUT_DIR/m3m5-git.txt"
