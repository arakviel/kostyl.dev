# yield-viz

Генерує дані для анімацій `::yield-viz` у лекції «Ітератори та IEnumerable».

```bash
dotnet run --project tools/yield-viz   # → public/yield-viz/*.json
```

- `Scenes.cs` — приклади з лекції. Виклики `t.Step` усередині ітераторів потрібні лише для запису й у показаний код не входять.
- `Trace.cs` — поля кінцевого автомата (`<>1__state`, `<>2__current`, локальні) читаються відображенням зі справжнього об'єкта.
- Вивід кожної сцени звіряється з виводом у лекції, інакше генерація падає.

Значення `<>1__state` — деталь реалізації компілятора: після оновлення SDK перегенеруйте й перевірте пояснення кроків.

Плеєр: `components/viz/VizPlayer.vue`, сцена: `components/viz/YieldStage.vue`, компонент: `components/content/YieldViz.vue`.
