#!/bin/sh
# Копія сайту dev-notes зі станом після лекції N: ./apply.sh 3 ~/dev-notes-ci
set -e
here=$(cd "$(dirname "$0")" && pwd)
last=${1:?вкажіть номер лекції, наприклад 1}
target=${2:?вкажіть порожню папку для копії}
mkdir -p "$target"
( cd "$here/../dev-notes" && find . -type f ! -name .DS_Store | while IFS= read -r f; do
    mkdir -p "$target/$(dirname "$f")"; cp "$f" "$target/$f"
  done )
for layer in "$here"/[0-9][0-9]-*; do
  number=$(basename "$layer" | cut -c1-2)
  [ "${number#0}" -le "$last" ] || continue
  ( cd "$layer" && find . -type f ! -name .DS_Store ! -path './draft/*' | while IFS= read -r f; do
      mkdir -p "$target/$(dirname "$f")"; cp "$f" "$target/$f"
    done )
done
echo "Готово: $target"
