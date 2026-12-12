#!/usr/bin/env bash
# Сценарії відмов на MockGateway. Спершу запустіть MockGateway і SmsNotifier (порти 5141 і 5140).
# Дві останні цифри номера: 01 — відмова, 02 — тимчасовий збій, 03 — не доставлено, 04 — загублена відповідь.
set -euo pipefail
app=http://localhost:5140

send() { curl -s -o /dev/null -w "%{http_code}" -X POST "$app/sms" -H 'Content-Type: application/json' -d "$1"; }

curl -s -X DELETE http://localhost:5141/    # очистити MockGateway

for pair in turbosms:50 alphasms:67 twilio:93; do
  for scenario in 01 02 03 04; do
    send "{\"phone\":\"+380${pair#*:}00000$scenario\",\"text\":\"Сценарій $scenario\",\"provider\":\"${pair%:*}\"}" >/dev/null
  done
done

echo -n "Чотири SMS на один номер: "
for _ in 1 2 3 4; do send '{"phone":"+380990000055","text":"Ліміт"}'; echo -n " "; done
echo

echo "Чекаємо на повтори й звіти про доставку (15 с)..."
sleep 15
curl -s "$app/sms" | python3 -c '
import json, sys
row = "%3s  %-8s  %-13s  %-9s  %-5s  %s"
print(row % ("id", "provider", "phone", "status", "tries", "lastError"))
for s in json.load(sys.stdin):
    error = (s["lastError"] or "")[:55]
    print(row % (s["id"], s["provider"], s["phone"], s["status"], s["attempts"], error))
'
