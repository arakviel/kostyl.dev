#!/usr/bin/env bash
set -euo pipefail

# Детерміновані сценарії для Модуля 1 (CLI) і Модуля 2 (Git основи).
# Не змінює глобальний ~/.gitconfig і працює у тимчасовій папці.

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
SAMPLE_SRC="$SCRIPT_DIR/../dev-notes"
OUT_DIR="$SCRIPT_DIR/../outputs"
mkdir -p "$OUT_DIR"

WORK="$(mktemp -d "${TMPDIR:-/tmp}/dev-notes-m1m2.XXXXXX")"
trap 'rm -rf "$WORK"' EXIT

export HOME="$WORK/home"
export GIT_CONFIG_NOSYSTEM=1
export LC_ALL=C.UTF-8
mkdir -p "$HOME/projects"
cp -R "$SAMPLE_SRC" "$HOME/projects/dev-notes"

# ---- Модуль 1: CLI ----
{
  echo "=== git and shell versions ==="
  git --version
  bash --version | head -n 1

  echo "=== pwd / ls / cd ==="
  cd "$HOME/projects/dev-notes"
  pwd | sed "s|$HOME|/home/iryna|g"
  ls
  ls -a
  ls -l

  echo "=== missing file & exit code ==="
  cd "$HOME"
  cat index.html 2>&1 || echo "exit=$?"
  cd "$HOME/projects/dev-notes"
  cat index.html > /dev/null
  echo "exit=$?"

  echo "=== mkdir -p, touch, cp, mv, rm ==="
  mkdir -p assets/icons
  touch draft.html
  cp index.html index-backup.html
  mv draft.html notes-draft.html
  ls -l assets/icons index-backup.html notes-draft.html
  rm index-backup.html notes-draft.html
  rm -r assets

  echo "=== grep, find, wc, pipes ==="
  find . -type f | sort
  grep -n "site-nav" index.html
  grep -rn "href=\"contacts.html\"" ./*.html | sort
  grep -rn "href=\"contacts.html\"" ./*.html | wc -l | tr -d ' '
} > "$OUT_DIR/m1-cli.txt"

# ---- Модуль 2: Git локально ----
export GIT_AUTHOR_NAME="Iryna Bondar"
export GIT_AUTHOR_EMAIL="iryna@example.com"
export GIT_COMMITTER_NAME="Iryna Bondar"
export GIT_COMMITTER_EMAIL="iryna@example.com"

tick() {
  local ts="$1"
  export GIT_AUTHOR_DATE="$ts"
  export GIT_COMMITTER_DATE="$ts"
}

cd "$HOME/projects/dev-notes"
{
  echo "=== git config ==="
  git config --global user.name "Iryna Bondar"
  git config --global user.email "iryna@example.com"
  git config --global init.defaultBranch main
  git config --global core.editor "code --wait"
  git config --global core.autocrlf input
  git config --global --list

  echo "=== git init & status ==="
  git init
  git status

  echo "=== .gitignore ==="
  cat <<'EOF' > .gitignore
# Operating system files
.DS_Store
Thumbs.db

# Editor settings
.vscode/

# Temporary files
*.tmp
*.log

# Local secrets
.env
EOF
  touch draft.tmp
  printf 'FORM_API_KEY=demo-only-not-real\n' > .env
  git status

  echo "=== initial commit ==="
  tick "2026-12-01T10:00:00+02:00"
  git add .
  git status --short
  git commit -m "Add initial dev-notes static site"
  git status

  echo "=== edit nav + styles & git diff ==="
  python3 - <<'PY'
from pathlib import Path
p = Path("index.html")
p.write_text(p.read_text(encoding="utf-8").replace("Нотатки</a>", "Статті</a>", 1), encoding="utf-8")
c = Path("css/style.css")
c.write_text(c.read_text(encoding="utf-8").replace("--accent: #2563eb;", "--accent: #1d4ed8;", 1), encoding="utf-8")
PY
  git status
  git diff index.html

  echo "=== stage & restore --staged ==="
  git add index.html css/style.css
  git status --short
  git restore --staged css/style.css
  git status --short
  git diff --staged index.html

  echo "=== atomic commits ==="
  tick "2026-12-01T10:20:00+02:00"
  git commit -m "Rename navigation label in index.html"
  tick "2026-12-01T10:35:00+02:00"
  git add css/style.css
  git commit -m "Darken primary accent color"

  echo "=== git log & git show ==="
  git log --oneline
  git show --stat HEAD
  git show HEAD~1:index.html | grep "articles.html"

  echo "=== git rm --cached demo ==="
  printf 'API_KEY=sample-placeholder\n' > config.local.txt
  git add config.local.txt
  tick "2026-12-01T10:50:00+02:00"
  git commit -m "Add temporary local config"
  printf '\nconfig.local.txt\n' >> .gitignore
  git status
  git rm --cached config.local.txt
  tick "2026-12-01T10:55:00+02:00"
  git commit -m "Stop tracking local config file"
  git ls-files | sort

  echo "=== git objects (.git internals) ==="
  git cat-file -t HEAD
  git cat-file -p HEAD
  git log --oneline --decorate
} > "$OUT_DIR/m2-git-basics.txt"

sed -i.bak "s|$HOME|/home/iryna|g" "$OUT_DIR/m2-git-basics.txt" && rm -f "$OUT_DIR/m2-git-basics.txt.bak"
echo "Generated: $OUT_DIR/m1-cli.txt, $OUT_DIR/m2-git-basics.txt"
