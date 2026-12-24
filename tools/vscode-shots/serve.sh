#!/bin/sh
# VS Code Web для знімків: sh tools/vscode-shots/serve.sh   (зупинити Ctrl+C)
# Прапорець --accept-server-license-terms приймає ліцензію сервера VS Code від імені власника машини.
work=${KOSTYL_SHOTS_DIR:-$HOME/.cache/kostyl-shots}
export DOTNET_ROOT=${DOTNET_ROOT:-$HOME/.local/share/mise/installs/dotnet/10.0.404}
export PATH="$DOTNET_ROOT:$PATH" DOTNET_CLI_TELEMETRY_OPTOUT=1
mkdir -p "$work/sw"
exec code serve-web --host 127.0.0.1 --port "${KOSTYL_CODE_PORT:-8089}" \
  --without-connection-token --accept-server-license-terms --server-data-dir "$work/sw"
