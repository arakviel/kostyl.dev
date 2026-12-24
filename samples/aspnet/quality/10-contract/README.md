# Стан проєкту після лекції «Контракт API»

Лекція: https://kostyl.dev/csharp/aspnet/quality/api-contract

Нове порівняно зі станом після лекції 09:

- `openapi.json` створюється під час build і лежить у репозиторії;
- відповіді описані типами (`TypedResults`), помилки мають формат `application/problem+json`;
- `OpenApiContractTests` звіряє відповіді API з `openapi.json`;
- `web/` — типи TypeScript, згенеровані з контракту;
- `tools/contract.cs` — усі перевірки контракту однією командою.

Потрібні [oasdiff](https://github.com/oasdiff/oasdiff) 1.46.0 у `PATH` і Node.js 24 або новіший.

```bash
./apply.sh ~/tm-contract
cd ~/tm-contract && git init && git add -A && git commit -m "Contract"
dotnet tool restore && dotnet build
npm --prefix web install
dotnet run tools/contract.cs
```
