#!/bin/sh
# Чотири різні траси: успіх, відмова картки, банк не відповів, некоректна сума.
url=http://localhost:5115

send() {
  curl -s -o /dev/null -w "$1: %{http_code}\n" "$url/orders" \
    -H 'Content-Type: application/json' \
    -d "{\"customerId\":42,\"total\":$2,\"cardNumber\":\"$3\",\"items\":[\"keyboard\"]}"
}

send ok 1200 4111111111111111
send declined 700 4000000000000000
send bank-timeout 900 4000000000009999
send invalid -5 4111111111111111
