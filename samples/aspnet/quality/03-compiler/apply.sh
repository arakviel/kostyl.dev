#!/bin/sh
# Копія проєкту після лекцій 02 і 03: ./apply.sh ~/tm-compiler
set -e
here=$(cd "$(dirname "$0")" && pwd)
target=${1:?вкажіть порожню папку для копії}
sh "$here/../02-format/apply.sh" "$target" >/dev/null
( cd "$here" && find . -type f ! -name apply.sh ! -name README.md ! -name .DS_Store | while IFS= read -r f; do
    mkdir -p "$target/$(dirname "$f")"; cp "$f" "$target/$f"
  done )
echo "Готово: $target"
