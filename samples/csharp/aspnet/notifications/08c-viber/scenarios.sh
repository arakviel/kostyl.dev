#!/usr/bin/env bash
# Повний прогін на MockViber. Спершу запустіть MockViber і ViberNotifier (порти 5151 і 5150)
# на порожній базі viber.db.
set -euo pipefail
app=http://localhost:5150
mock=http://localhost:5151

post() { curl -s -w " [%{http_code}]\n" -X POST "$app$1" -H 'Content-Type: application/json' -d "$2"; }
business() { curl -s -o /dev/null -w "%{http_code} " -X POST "$app/viber/business" -H 'Content-Type: application/json' -d "$1"; }
pause() { sleep "${1:-3}"; }

curl -s -X DELETE "$mock/"    # очистити MockViber

echo "--- Реєстрація webhook"
curl -s -w " [%{http_code}]\n" -X POST "$app/viber/bot/webhook-registration"

echo "--- Повідомлення бота до підписки"
post /viber/bot/notify '{"userId":7,"text":"Замовлення №42 відправлено"}'

echo "--- Deep link для користувача 7"
link=$(curl -s "$app/viber/bot/link?userId=7")
echo "$link"
context=$(echo "$link" | python3 -c 'import json,sys; print(json.load(sys.stdin)["context"])')

echo "--- Користувач відкрив чат за посиланням"
curl -s -o /dev/null -X POST "$mock/user/open" -d "context=$context"
pause
curl -s "$app/viber/bot/subscribers"; echo
post /viber/bot/notify '{"userId":7,"text":"Замовлення №42 відправлено"}'

echo "--- Користувач написав боту"
curl -s -o /dev/null -X POST "$mock/user/message" --data-urlencode 'text=Привіт'
pause
curl -s "$app/viber/bot/subscribers"; echo
post /viber/bot/notify '{"userId":7,"text":"Замовлення №42 відправлено","buttonText":"Відстежити","buttonUrl":"https://example.com/orders/42"}'

echo "--- Business Messages"
# Останні дві цифри номера задають поведінку MockViber: 01 — відмова, 02 — тимчасовий збій, 03 — немає Viber.
business '{"phone":"050 123 45 67","text":"Замовлення №42 відправлено","buttonText":"Відстежити","buttonUrl":"https://example.com/orders/42","smsText":"Замовлення 42 відправлено"}'
business '{"phone":"+380671112203","text":"Ваш код: 4821","smsText":"Ваш код: 4821","provider":"alphasms"}'
business '{"phone":"+380501112203","text":"Ваш код: 7310"}'
business '{"phone":"+380931112202","text":"Нагадування: заняття о 18:00","provider":"alphasms"}'
business '{"phone":"+380661112201","text":"Нагадування: заняття о 18:00"}'
business '{"phone":"+380991112203","text":"Ваш код: 9999","smsText":"Ваш код: 9999"}'

echo
echo "Чекаємо на повтори й звіти про доставку (12 с)..."
pause 12
curl -s "$app/viber/messages" | python3 -c '
import json, sys
row = "%3s  %-8s  %-14s  %-9s  %-5s  %-5s  %s"
print(row % ("id", "channel", "recipient", "status", "via", "tries", "lastError"))
for m in json.load(sys.stdin):
    error = (m["lastError"] or "")[:55]
    print(row % (m["id"], m["channel"], m["recipient"][:14], m["status"],
                 m["deliveredVia"] or "", m["attempts"], error))
'

echo "--- Callback з чужим підписом"
curl -s -w "[%{http_code}]\n" -X POST "$app/webhooks/viber" -H 'Content-Type: application/json' \
  -H 'X-Viber-Content-Signature: 00ff' -d '{"event":"seen"}'
