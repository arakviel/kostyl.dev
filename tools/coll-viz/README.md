# coll-viz

Генерує дані для анімацій `::coll-viz` у лекціях про колекції.

```bash
dotnet run --project tools/coll-viz   # → public/coll-viz/*.json
```

- `Catalog.cs` — сцени: `list-growth` (подвоєння масиву), `dictionary-buckets` (кошики, колізія, зміна розміру), `priority-heap` (купа з чотирма дітьми).
- Вміст масивів читається відображенням з приватних полів `_items`, `_buckets`, `_entries`, `_nodes`. Це деталі реалізації .NET: після оновлення SDK перегенеруйте; якщо поле зникло, генерація впаде.
- Порядок порівнянь у купі записує власний `IComparer`; розкладка після кожної операції звіряється з чергою без нього.
- Ключі словника цілі, бо хеш-коди рядків у кожному запуску інші.

Плеєр: `components/viz/VizPlayer.vue`, сцена: `components/viz/CollStage.vue`, компонент: `components/content/CollViz.vue`.
