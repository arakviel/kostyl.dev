#!/bin/sh
# Позначка на графіках: запустити після викладення нової версії (у CI це окремий крок).
# Використання: sh deploy-marker.sh "shop 1.1.0"
curl -s -u admin:admin -H 'Content-Type: application/json' \
  -d "{\"tags\":[\"deploy\"],\"text\":\"${1:-нова версія}\"}" \
  http://localhost:3000/api/annotations
echo
