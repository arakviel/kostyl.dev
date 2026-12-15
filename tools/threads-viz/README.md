# threads-viz

Генерує дані для анімацій `::threads-viz`: загублене оновлення, `lock`, deadlock та `async`/`await`.

```bash
dotnet run --project tools/threads-viz   # → public/threads-viz/*.json
```

- `Race.cs` — два справжні потоки. Порядок їхніх кроків задає режисер (семафорами), щоб сценарій відтворювався;
  те, що потік зупинився на блокуванні, перевіряється за його `ThreadState`.
- `Async.cs` — справжні async-методи; `<>1__state` і `bytes` читаються з кінцевого автомата, який згенерував
  компілятор. Лише для Debug-збірки.
- Якщо поведінка відрізняється від тієї, що показує анімація, генератор падає з помилкою.

Плеєр: `components/viz/VizPlayer.vue`, сцена: `components/viz/ThreadsStage.vue`, компонент: `components/content/ThreadsViz.vue`.
