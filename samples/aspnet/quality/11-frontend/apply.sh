#!/bin/sh
# Копія проєкту після лекції 11: ./apply.sh ~/tm-frontend
set -e
here=$(cd "$(dirname "$0")" && pwd)
target=${1:?вкажіть порожню папку для копії}
sh "$here/../10-contract/apply.sh" "$target" >/dev/null
( cd "$here" && find . -type f ! -name apply.sh ! -name README.md ! -name .DS_Store ! -path './draft/*' ! -path '*/node_modules/*' ! -path '*/dist/*' | while IFS= read -r f; do
    mkdir -p "$target/$(dirname "$f")"; cp "$f" "$target/$f"
  done )
# типи тепер живуть у web/src/api/client.ts
rm "$target/web/src/tasks.ts"
echo "Готово: $target"
