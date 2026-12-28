#!/usr/bin/env bash
# usage: sc.sh <project-folder> [all|voice|dry|record|build|check]
# The project folder lies inside the repository and holds scenario.mjs.
set -euo pipefail
HERE=$(cd "$(dirname "$0")" && pwd)
ROOT=$(git -C "$HERE" rev-parse --show-toplevel)
PROJECT=$(cd "$1" && pwd)
STEP=${2:-all}
case "$PROJECT" in "$ROOT"/*) ;; *) echo "The project folder must be inside $ROOT" >&2; exit 1 ;; esac
[ -f "$PROJECT/scenario.mjs" ] || { echo "No scenario.mjs in $PROJECT" >&2; exit 1; }
mkdir -p "$PROJECT/build" "$PROJECT/out"

docker image inspect kostyl-screencast >/dev/null 2>&1 || docker build -t kostyl-screencast "$HERE"

in_box() {
  docker run --rm --init --ipc=host --add-host=host.docker.internal:host-gateway -e TZ=Europe/Kyiv \
    -v "$ROOT:/repo" kostyl-screencast node "/repo/${HERE#"$ROOT"/}/$1" "/repo/${PROJECT#"$ROOT"/}" "${@:2}"
}

voice() {
  in_box lines.mjs
  "${HIGGS_PY:-/Users/arakviel/Work/higgs-tts/.venv/bin/python}" -I "$HERE/narrate.py" "$PROJECT"
}
record() {
  cp "${SC_CLICK:-/Users/arakviel/Work/media-assets/sfx/ui-click-soft.wav}" "$PROJECT/build/click.wav" 2>/dev/null || true
  in_box record.mjs "$@"
}

case "$STEP" in
  voice) voice ;;
  dry) in_box lines.mjs; record --dry ;;
  record) record ;;
  build) in_box build.mjs ;;
  check) in_box check.mjs ;;
  all)
    voice
    if grep -qE "mode: *['\"]cut['\"]" "$PROJECT/scenario.mjs"; then
      cp "${SC_CLICK:-/Users/arakviel/Work/media-assets/sfx/ui-click-soft.wav}" "$PROJECT/build/click.wav" 2>/dev/null || true
    else
      record
    fi
    in_box build.mjs
    in_box check.mjs
    ;;
  *) echo "Unknown step: $STEP" >&2; exit 1 ;;
esac
