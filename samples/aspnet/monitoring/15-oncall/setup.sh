#!/bin/sh
# Запуск стеку та початкове налаштування GoAlert. Виконувати один раз на чистих томах.
set -e
cd "$(dirname "$0")"

docker compose up -d --build

echo "Чекаю на GoAlert..."
until curl -sf -o /dev/null http://localhost:8081/health; do sleep 1; done

# Перший адміністратор створюється командою всередині контейнера.
docker compose exec -T goalert sh -c 'goalert add-user --admin --user admin --email admin@shop.example \
  --pass oncall-demo-pass --db-url "$GOALERT_DB_URL" --data-encryption-key "$GOALERT_DATA_ENCRYPTION_KEY"'

# Люди, розклад, ескалація та сервіс створюються через API.
dotnet run seed.cs

# Grafana перечитує адресу інтеграції з .env.
docker compose up -d grafana
