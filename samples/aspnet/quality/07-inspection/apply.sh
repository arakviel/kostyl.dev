#!/bin/sh
# Копія проєкту після лекції 07: ./apply.sh ~/tm-inspection
set -e
here=$(cd "$(dirname "$0")" && pwd)
target=${1:?вкажіть порожню папку для копії}
sh "$here/../06-analyzer/apply.sh" "$target" >/dev/null
# клас, яким ніхто не користується: InspectCode показав його як UnusedType
rm -f "$target/src/TaskManager.Infrastructure/ApiKeys.cs"
( cd "$here" && find . -type f ! -name apply.sh ! -name README.md ! -name .DS_Store | while IFS= read -r f; do
    mkdir -p "$target/$(dirname "$f")"; cp "$f" "$target/$f"
  done )
echo "Готово: $target"
