# call-viz

Генерує дані для анімацій `::call-viz`: списки викликів делегатів і віртуальні методи.

```bash
dotnet run --project tools/call-viz   # → public/call-viz/*.json
```

- `Delegates.cs` — `GetInvocationList` і порівняння посилань на справжні делегати.
- `Dispatch.cs` — слоти віртуальних методів будуються відображенням із типів, результати повертає runtime.
- Картка типу спрощує MethodTable: показано лише методи з прикладу.

Плеєр: `components/viz/VizPlayer.vue`, сцена: `components/viz/CallStage.vue`, компонент: `components/content/CallViz.vue`.
