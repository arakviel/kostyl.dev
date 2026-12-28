#!/bin/sh
# Чотири запити з різними наслідками: успіх, великий чек, відмова картки, некоректна сума.
url=${1:-http://localhost:5112}

send() {
  curl -s -o /dev/null -w "$1: %{http_code}\n" "$url/orders" \
    -H 'Content-Type: application/json' -H "X-Correlation-Id: $1" \
    -d "{\"customer\":{\"id\":42,\"email\":\"olena@example.com\",\"cardNumber\":\"$3\"},\"total\":$2,\"items\":[\"keyboard\"]}"
}

send demo-ok 1200 4111111111111111
send demo-big 9000 4111111111111111
send demo-declined 700 4000000000000000
send demo-invalid -5 4111111111111111
