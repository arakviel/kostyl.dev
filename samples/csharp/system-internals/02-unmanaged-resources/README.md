# Некеровані ресурси

Приклади до лекції `content/01.csharp/06.system-internals-concurrency/02.unmanaged-resources.md`. Запуск усіх: `../run-all.sh 02-unmanaged-resources`.

| Файл | Що показує |
|---|---|
| `problem.cs` | що втрачається без `Dispose` |
| `using.cs`, `forms.cs`, `lowered.cs` | конструкція `using` |
| `disposable.cs`, `subscription.cs` | власний `IDisposable` |
| `finalizer.cs`, `promoted.cs`, `pattern.cs` | фіналізатор і повний Dispose pattern |
| `safehandle.cs`, `weak-cache.cs` | `SafeHandle`, `WeakReference<T>` |
| `async.cs`, `resurrection.cs` | поглиблено |
| `errors/` | помилки компілятора |
| `tasks/`, `practice/` | розв'язки завдань |
