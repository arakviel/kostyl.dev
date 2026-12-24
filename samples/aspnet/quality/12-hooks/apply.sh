#!/bin/sh
# Копія проєкту після лекції 12: ./apply.sh ~/tm-hooks
set -e
here=$(cd "$(dirname "$0")" && pwd)
target=${1:?вкажіть порожню папку для копії}
sh "$here/../11-frontend/apply.sh" "$target" >/dev/null
( cd "$here" && find . -type f ! -name apply.sh ! -name README.md ! -name .DS_Store ! -path '*/node_modules/*' | while IFS= read -r f; do
    mkdir -p "$target/$(dirname "$f")"; cp "$f" "$target/$f"
  done )
echo "Готово: $target"
