#!/bin/sh
# Копія проєкту після лекції про форматування: ./apply.sh ~/tm-format
set -e
here=$(cd "$(dirname "$0")" && pwd)
target=${1:?вкажіть порожню папку для копії}
mkdir -p "$target"
cp -R "$here/../start/." "$target/"
find "$target" -type d \( -name bin -o -name obj \) -prune -exec rm -rf {} +
( cd "$here" && find . -type f ! -name apply.sh ! -name README.md ! -name .DS_Store | while IFS= read -r f; do
    mkdir -p "$target/$(dirname "$f")"; cp "$f" "$target/$f"
  done )
echo "Готово: $target"
