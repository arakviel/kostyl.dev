#!/bin/sh
# Імітація нічного резервного копіювання: коротка задача сама надсилає свій результат у Pushgateway.
set -eu

size=$((1000000 + $(date +%S) * 1000))
sleep 1

curl -s --data-binary @- http://localhost:9091/metrics/job/backup <<METRICS
# TYPE backup_last_success_timestamp_seconds gauge
backup_last_success_timestamp_seconds $(date +%s)
# TYPE backup_size_bytes gauge
backup_size_bytes $size
METRICS

echo "backup done, $size bytes"
