#!/usr/bin/env bash
# Перевірка samples/assembler на Windows (MASM) і Linux (NASM) через GitHub Actions
# у приватному репозиторії arakviel/asm-masm-check. Друкує журнал запуску.
# run.sh            усі лекції, гілка main
# run.sh 03-syntax  лише одна лекція, окрема гілка та окремий клон (можна запускати паралельно)
set -e
here=$(cd "$(dirname "$0")" && pwd)
only=${1:-}
repo=${ASM_CHECK_DIR:-${TMPDIR:-/tmp}/asm-masm-check${only:+-$only}}
[ -d "$repo/.git" ] || gh repo clone arakviel/asm-masm-check "$repo" -- -q
cd "$repo"
git pull -q 2>/dev/null || true
[ -z "$only" ] || git checkout -q -B "check/$only"
rm -rf .github scripts samples
cp -R "$here/repo/." .
cp -R "$here/../../samples/assembler" samples
[ -z "$only" ] || find samples/fundamentals -mindepth 1 -maxdepth 1 ! -name "$only" -exec rm -rf {} +
git add -A
git commit -qm "check: samples/assembler ${only}" || { echo "без змін"; exit 0; }
git push -q ${only:+-f} -u origin HEAD
sha=$(git rev-parse HEAD); id=""
for _ in $(seq 30); do
  id=$(gh run list --commit "$sha" --json databaseId -q '.[0].databaseId'); [ -n "$id" ] && break; sleep 3
done
gh run watch "$id" --exit-status > /dev/null || echo "запуск завершився з помилкою"
gh run view "$id" --log
