#!/bin/sh
# Копія проєкту після лекцій 03 і 04: ./apply.sh ~/tm-analyzers
set -e
here=$(cd "$(dirname "$0")" && pwd)
target=${1:?вкажіть порожню папку для копії}
sh "$here/../03-compiler/apply.sh" "$target" >/dev/null
( cd "$here" && find . -type f ! -name apply.sh ! -name README.md ! -name .DS_Store ! -path './draft/*' | while IFS= read -r f; do
    mkdir -p "$target/$(dirname "$f")"; cp "$f" "$target/$f"
  done )
echo "Готово: $target"
