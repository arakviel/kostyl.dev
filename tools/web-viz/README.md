# web-viz

Генерує дані для анімацій `::web-viz`: конвеєр middleware та часи життя сервісів.

```bash
dotnet run --project tools/web-viz   # → public/web-viz/*.json
```

- `Pipeline.cs` — справжній застосунок на Kestrel (порт вибирає система) і справжні HTTP-запити.
- `Lifetimes.cs` — справжній `ServiceCollection`: номери екземплярів, порядок `Dispose` і захоплена залежність.

Плеєр: `components/viz/VizPlayer.vue`, сцена: `components/viz/WebStage.vue`, компонент: `components/content/WebViz.vue`.
