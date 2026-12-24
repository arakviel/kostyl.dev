#!/bin/sh
# Копія проєкту після лекції 05: ./apply.sh ~/tm-security
set -e
here=$(cd "$(dirname "$0")" && pwd)
target=${1:?вкажіть порожню папку для копії}
sh "$here/../04-analyzers/apply.sh" "$target" >/dev/null
( cd "$here" && find . -type f ! -name apply.sh ! -name README.md ! -name .DS_Store | while IFS= read -r f; do
    mkdir -p "$target/$(dirname "$f")"; cp "$f" "$target/$f"
  done )
echo "Готово: $target"
