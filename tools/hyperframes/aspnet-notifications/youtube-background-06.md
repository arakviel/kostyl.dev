# YouTube: матеріали для завантаження (Background Services)

Видимість: **Unlisted**. Аудиторія: не для дітей.
Після завантаження ID відео вписати в колонку «ID».

| Файл | Назва | ID |
|---|---|---|
| `background-06-scope/renders/background-06-scope.mp4` | ASP.NET Core: чому singleton не бере scoped-сервіс | ORPVKJZOV_k |
| `background-06-lost-queue/renders/background-06-lost-queue.mp4` | ASP.NET Core: чому 202 Accepted не гарантує виконання | dv0wlhxP8vE |

## Опис 1

Фоновий сервіс живе весь час роботи застосунку, тому scoped-сервіси отримує через власний scope на кожну одиницю роботи.
ASP.NET Core, .NET 10: IServiceScopeFactory, CreateAsyncScope, DbContext.

Лекція: Background Services на kostyl.dev

## Опис 2

Черга в пам'яті прибирає очікування клієнта, але не гарантує виконання задач: після зупинки застосунку вони зникають.
ASP.NET Core, .NET 10: Channel, BackgroundService, 202 Accepted.

Лекція: Background Services на kostyl.dev
