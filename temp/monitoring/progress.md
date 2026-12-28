# Модуль «Моніторинг»: стан роботи

Читати після стиснення контексту або в новій сесії. План: `temp/monitoring/implementation_plan.md`.
Норми: `.agents/skills/college-lectures/SKILL.md`, `.agents/skills/screencast-guides/SKILL.md` (перечитати: рушій озвучення тепер Higgs).

## Доручення автора
- 2026-12-26: «всі наступні матеріали пиши в автономному режимі, без моєї взаємодії». Планів на погодження не надсилати.
  Трактування: 01–03, далі 04–17 за планом. Лекцію 15 переробити (Grafana OnCall OSS архівовано 2026-03-24).
- Не комітити, не пушити, на YouTube не викладати. Ролики лишаються в `tools/screencasts/`.
- У кожної лекції свій демо-проєкт `samples/aspnet/monitoring/NN-*`; перший ролик кожної лекції: детальний огляд проєкту.
- `+` як знак наголосу в speak не ставити. Чужі Docker-контейнери не чіпати.

## Робочі прийоми
- Перед записом термінала в VS Code: `docker compose up -d` з копії в `/tmp/kostyl-cast-demo/<demo>/`; VS Code Web:
  `sh tools/vscode-shots/serve.sh`; `open(s)` у `monitoring-01-common.mjs` довіряє папку (інакше особистий shell-профіль).
- Dev-сервер для перевірки: `NODE_OPTIONS=--max-old-space-size=12288 node node_modules/nuxt/bin/nuxt.mjs dev --port 3010`
  (3000 займає Grafana); перевірка: scratchpad `page.py` (битих зображень, сирого MDC, pageerror).

## Пам'ять і процеси
Higgs ~12 ГБ. Під час озвучення демо-контейнери не запускати. Репліки кешуються в `build/vo/`.
Mac засинає: запускати під `caffeinate -i`.

## Чекліст
- [x] 01 observability-intro: текст, скріншоти, 4 ролики, сторінка перевірена. Автор ще не слухав.
- [x] 02 health-checks: текст, схеми, скріншоти, 4 ролики, сторінка перевірена.
- [ ] 03 dotnet-metrics, 04 prometheus-intro, 05 aspnet-prometheus, 06 promql: текст готовий; чекають озвучення й запису.
- [ ] 07 grafana-setup: текст, схеми, скріншоти, сценарії готові; чекає озвучення, запису, перевірки сторінки.
- [ ] 08 grafana-dashboards-advanced: текст, схеми, скріншоти, сценарії готові; чекає озвучення, запису, перевірки сторінки.
- [ ] 09 serilog: демо (Docker, порт 5111), текст, 2 схеми, сценарії `monitoring-09-{0-overview,1-structured}` (dry ще не запускались: потрібен VS Code Web).
- [ ] 10 loki-alloy: демо (порти 5112, 3100, 12345, 3000), текст, 2 схеми, 5 скріншотів (`monitoring-10-shots.py`), сценарії `monitoring-10-{0-overview,1-logql}` (dry лише 1).
- [x] 11 otel-tracing: демо (shop 5114, payment, postgres, Aspire 18888), текст, 2 схеми, 4 скріншоти (`monitoring-11-shots.py`); сценарії `monitoring-11-{0-overview,1-traces}` (1 — dry пройдено).
- [x] 12 grafana-tempo: демо (shop 5115, grafana 3000), текст, 2 схеми, 6 скріншотів (`monitoring-12-shots.py`), сценарії `monitoring-12-{0-overview,1-traceql,2-correlation}` (1, 2 — dry пройдено). Копія /tmp/kostyl-cast-demo/tempo-demo; перед записом `dotnet run load.cs 3 900`, 5 хв.
- [x] 13 lgtm-full-stack: демо (shop 5116, grafana 3000, `.env` з demo-grafana-pass, інцидент `BANK_SLOW_ABOVE=3000`), текст, 2 схеми, 4 скріншоти (`monitoring-13-shots.py`), сценарії `monitoring-13-{0-overview,1-incident}` (1 — dry пройдено). Перед записом 13-1: навантаження 5 1800, 3 хв норми, інцидент, ще 3 хв.
- [x] 14 grafana-alerts: демо (shop 5117, grafana 3000, mailpit 8025, hooks), текст, 2 схеми, 6 скріншотів (`monitoring-14-shots.py`), сценарії `monitoring-14-{0-overview,1-firing}` (1 — dry пройдено). Telegram у демо не перевірявся (потрібен токен бота). Перед записом 14-1: чисті томи, `load.cs 5 1800`.
- [ ] 15 on-call (GoAlert замість архівованого OnCall): демо `15-oncall` (`sh setup.sh`; порти 8081, 3000, 5118, 5119), текст, 2 схеми, 7 скріншотів (`monitoring-15-shots.py`), сценарії `monitoring-15-{0-overview,1-paging}` (dry лише 1).
- [ ] 16 k6-load-testing: демо `16-k6` (пул 5/20; порт 5120; вихід `-o opentelemetry`), текст, 2 схеми, дашборд, сценарії `monitoring-16-{0-overview,1-bottleneck}` (dry лише 1; перед записом два прогони load.js).
- [ ] 17 pyroscope-profiling: демо `17-pyroscope` (shop на linux/amd64: span profiles лише x86_64; порти 5121, 4040, 3000), текст, 2 схеми, 4 скріншоти (`monitoring-17-shots.py before` / `diff <час>`), сценарії `monitoring-17-{0-overview,1-profiles,2-before-after}` (dry ще не запускались; перед записом див. коментарі в сценаріях).

## Лекція 03 (стан)
Демо `03-metrics`, текст, 3 схеми, 4 сценарії `monitoring-03-*` (копія в `/tmp/kostyl-cast-demo/metrics-demo`).
Dry-прогони всіх чотирьох пройшли. Лишилось: озвучення, запис, перевірка сторінки в браузері.

## Лекція 04 (стан)
Демо `04-prometheus` (конфіг у репо має 2 задачі, третю лекція додає з `pushgateway-job.yml`), текст, 3 схеми, 6 скріншотів
(`monitoring-04-shots.py`; 08-graph варто перезняти, коли Prometheus попрацює кілька хвилин), 3 сценарії `monitoring-04-*`,
dry пройшли. Копія для запису: `/tmp/kostyl-cast-demo/prometheus-demo` (оригінал конфігу `.vscode/prometheus.orig.yml`).
Перед записом: `docker compose down -v` у копії. Лишилось: озвучення, запис, перевірка сторінки.

## Лекція 02: відео записані (2026-12-27), 4 ролики в out/, кредит Higgs доданий у 02–06

## Черга озвучення
Після 02: 03 (4 ролики), 04 (3 ролики). Запис — тільки після озвучення кожного блоку.

## Лекція 05 (стан)
Демо `05-aspnet-prometheus` (магазин з лекції 03 + OTel 1.22, /metrics на порту 9464), текст, 3 схеми, 4 скріншоти
(`monitoring-05-shots.py`), 3 сценарії `monitoring-05-*`, dry 0 і 1 пройшли. Копія: `/tmp/kostyl-cast-demo/aspnet-prometheus-demo`.
Перед записом 05-2-check: запустити копію і навантаження `load.cs 20 45; 60 40; 15 150`, чекати ~4 хв.
Лишилось: озвучення, запис, перевірка сторінки.

## Лекція 06 (стан)
Демо `06-promql` (дві копії, api2 з помилками й повільна), текст, 3 схеми, 4 графіки (`monitoring-06-shots.py`),
3 сценарії `monitoring-06-*` (dry ще не запускались). Копія: `/tmp/kostyl-cast-demo/promql-demo`.
Перед 06-1/06-2: запустити копію та `dotnet run load.cs 20 1800`, чекати 3+ хв.

## Лекція 07 (стан)
Демо `07-grafana` (порти 5108, 9090, 3000; `grafana/shop-api.json`), лекція, 2 схеми, 7 скріншотів (`monitoring-07-shots.py`),
3 сценарії `monitoring-07-*`, dry усіх пройшли. Копія: `/tmp/kostyl-cast-demo/grafana-demo`.
Озвучення: `sc.sh tools/screencasts/monitoring-07-<n> voice` після завершення черги 03–06.
Перед записом 07-1 і 07-2: свіжий том (`docker compose down -v`, `up -d`), `dotnet run load.cs 20 1800`, чекати 5 хв.
Нюанс: редактор запитів Grafana у контейнері запису заввишки 5 px, тому сценарії викликають `tallEditor(page)`.

## Лекція 08 (стан)
Демо `08-grafana-dashboards` (порти 5109, 5110; дашборди й провайдер у `grafana/`, генератор JSON лише в scratchpad),
лекція, 2 схеми, 6 скріншотів (`monitoring-08-shots.py`), сценарії `monitoring-08-*`: dry 1 і 2 пройшли, 0 (VS Code) ні.
Перед записом: свіжі томи, `load.cs 20 1800`, чекати 5 хв. Копія: `/tmp/kostyl-cast-demo/dashboards-demo`.

## Нестача пам'яті (2026-12-27, ніч)
Claude Code зупинив фонові задачі: озвучення 03–06, VS Code Web, dry 06. Озвучено: 03-0 повністю, 03-1 три репліки
(кеш у `build/vo/`, повторний запуск продовжить). Важкі процеси без згоди автора не перезапускати.
Ще не зроблено: dry `monitoring-06-*` і `monitoring-08-0-overview`, перевірка сторінок 07 і 08 у браузері.

## Підсумок 2026-12-27
Текст усіх 17 лекцій написано; сторінки 03–17 перевірено в dev-сервері (битих зображень, сирого MDC, pageerror немає).
Залишились озвучення, dry VS Code-сценаріїв і запис роликів (лише за згодою автора: пам'ять).

## 2026-12-28: озвучення й запис (дозволено автором: «роби все по плану»)
- Озвучення всіх 39 сценаріїв (242 репліки) одним процесом: scratchpad `voice_all.py`, лог `voice.log`
  (/private/tmp/claude-501/s/747623424681/scratchpad). Повторний запуск продовжує з кешу `build/vo/`. Потрібен запущений VoiceStudio (:3900).
- Після перезавантаження зникли: `/tmp/kostyl-cast-demo/` (відновлює scratchpad `prep.py`), кеш дублів, образи Docker,
  дані VS Code Web (розширення C# встановлено знову в `~/.cache/kostyl-shots/sw`).
- Далі по черзі для кожної лекції: підняти демо з копії, `dry`, `record`, `build`, `check`, переглянути кадри, зупинити демо.
