#!/usr/bin/env bash
# Прогін сценаріїв. Перед запуском: dotnet run у MockTelegramGateway та CodeVerifier
set -euo pipefail

APP=http://localhost:5160
MOCK=http://localhost:5161
H='Content-Type: application/json'

start()  { curl -s -X POST $APP/verification -H "$H" -d "{\"phone\":\"$1\"}"; }
check()  { curl -s -w " [%{http_code}]\n" -X POST $APP/verification/$1/check -H "$H" -d "{\"code\":\"$2\"}"; }
status() { curl -s $APP/verification/$1; echo; }
id_of()  { sed -E 's/.*"id":"([^"]+)".*/\1/'; }
code()   { curl -s $MOCK/codes/$1; }

curl -s -X DELETE $MOCK/

echo "--- 1. Номер із Telegram"
reply=$(start "050 123 45 67"); echo "$reply"
id=$(echo "$reply" | id_of)
sleep 3; status $id
check $id 000000
check $id "$(code +380501234567)"
check $id "$(code +380501234567)"

echo "--- 2. Повторний запит раніше ніж за хвилину"
curl -s -w " [%{http_code}]\n" -X POST $APP/verification -H "$H" -d '{"phone":"+380501234567"}'

echo "--- 3. Номер без Telegram: код іде SMS"
reply=$(start "+380671234500"); echo "$reply"
check $(echo "$reply" | id_of) "$(code +380671234500)"

echo "--- 4. Телефон офлайн: повідомлення протерміновується"
id=$(start "+380931234503" | id_of)
sleep 3; status $id

echo "--- 5. Відкликаний код не приймається"
id=$(start "+380991234567" | id_of)
curl -s -w "[%{http_code}]\n" -X DELETE $APP/verification/$id
check $id "$(code +380991234567)"

echo "--- 6. Перебір коду"
id=$(start "+380661234567" | id_of)
for guess in 000001 000002 000003 000004 000005 000006; do check $id $guess; done

echo "--- 7. Звіт із чужим підписом"
curl -s -w "[%{http_code}]\n" -X POST $APP/webhooks/telegram-gateway -H "$H" \
  -H "X-Request-Timestamp: $(date +%s)" -H "X-Request-Signature: 00" -d '{"request_id":"x"}'
