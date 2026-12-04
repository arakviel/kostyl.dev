# OIDC та Keycloak в ASP.NET Core (.NET 10)

Демонстраційний проєкт до лекцій `09. OpenID Connect` та `10. Keycloak в ASP.NET Core`.

## Склад рішення

- `docker-compose.yml` — швидкий запуск Keycloak 26 у `start-dev` з автоматичним імпортом realm `kostyl-demo` (`keycloak/realm-export.json`).
- `docker-compose.postgres.yml` — приклад запуску Keycloak із PostgreSQL 17.
- `WebAppA` (`http://localhost:5001`) — ASP.NET Core OIDC Client (`AddCookie` + `AddOpenIdConnect`, Authorization Code Flow + PKCE, декодування токенів, виклик `ProtectedApi`).
- `WebAppB` (`http://localhost:5002`) — другий OIDC Client для демонстрації Single Sign-On (SSO) та Single Sign-Out.
- `ProtectedApi` (`http://localhost:5003`) — Resource Server (`AddJwtBearer` + `KeycloakRolesClaimsTransformer` для `realm_access` і `resource_access`).
- `M2mWorker` — консольний клієнт із `Client Credentials Flow` та потокобезпечним кешуванням токена (`SemaphoreSlim`).
- `OidcKeycloak.Tests` — інтеграційні та модульні тести (`xUnit` + `WebApplicationFactory`), які працюють без запущеного Docker.

## Швидкий старт

```bash
# 1. Запустити Keycloak із готовим realm kostyl-demo
docker compose up -d

# 2. В окремих терміналах запустити застосунки
dotnet run --project ProtectedApi
dotnet run --project WebAppA
dotnet run --project WebAppB

# 3. Запустити M2M worker
dotnet run --project M2mWorker

# 4. Запустити тести (працюють і без Docker)
dotnet test
```

## Тестові облікові записи (realm `kostyl-demo`)

| Користувач | Пароль | Realm Roles | Client Roles (`orders-api`) |
|---|---|---|---|
| `olena` | `Password123!` | `student` | `orders.read` |
| `taras` | `Password123!` | `student`, `admin` | `orders.read`, `orders.write` |

Admin Console: `http://localhost:8080` (`admin` / `admin`).
