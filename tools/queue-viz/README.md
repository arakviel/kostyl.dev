# queue-viz

Генерує дані для анімацій `::queue-viz`: обмежений канал і черги пулу потоків.

```bash
dotnet run --project tools/queue-viz   # → public/queue-viz/*.json
```

- `Channels.cs` — операції над справжнім `Channel<int>`; кожен стан звіряється з `Reader.Count` і прочитаними значеннями.
- `Pool.cs` — сценарій на справжньому пулі з двома потоками (програма перезапускає себе з `DOTNET_PROCESSOR_COUNT=2`). Порядок подій заданий сигналами; якщо задачі виконаються інакше, ніж показує анімація, генерація впаде.
- Обидві сцени з потоками мають під собою примітку, що це один із можливих сценаріїв.

Плеєр: `components/viz/VizPlayer.vue`, сцена: `components/viz/QueueStage.vue`, компонент: `components/content/QueueViz.vue`.
