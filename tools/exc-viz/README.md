# exc-viz

Генерує дані для анімацій `::exc-viz` у лекціях про винятки.

```bash
dotnet run --project tools/exc-viz   # → public/exc-viz/*.json
```

- `Catalog.cs` — приклади з лекцій. Виклики `r.*` потрібні лише для запису й у показаний код не входять.
- Порядок фільтрів, `finally` і `catch` та вивід консолі записуються з реального виконання.
- Перший прохід для кадрів без фільтра (пропуск `catch` іншого типу, кадри без `catch`) runtime не дає спостерігати: ці кроки пояснювальні.

Плеєр: `components/viz/VizPlayer.vue`, сцена: `components/viz/ExcStage.vue`, компонент: `components/content/ExcViz.vue`.
