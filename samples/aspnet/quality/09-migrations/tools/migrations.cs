// Перевірка міграцій. Запуск із кореня:
//   dotnet run tools/migrations.cs -- <остання випущена міграція>
// Створює artifacts/migration.sql з новими міграціями та перевіряє його Squawk.
using System.Diagnostics;

const string output = "artifacts/migration.sql";

if (args.Length != 1)
{
    await Console.Error.WriteLineAsync("Вкажіть останню випущену міграцію.");
    return 2;
}

string[] projects =
[
    "--project",
    "src/TaskManager.Infrastructure",
    "--startup-project",
    "src/TaskManager.Api",
];

// модель і міграції збігаються
var pending = await RunAsync(
    "dotnet",
    ["ef", "migrations", "has-pending-model-changes", .. projects]
);
if (pending != 0)
{
    return pending;
}

// SQL лише нових міграцій; без --idempotent, бо в блоки DO Squawk не заглядає
var script = await RunAsync(
    "dotnet",
    ["ef", "migrations", "script", args[0], "--output", output, "--no-build", .. projects]
);
if (script != 0)
{
    return script;
}

// без тайм-аутів ALTER TABLE чекає на блокування скільки завгодно, а за ним стають усі запити
var sql = (await File.ReadAllTextAsync(output)).TrimStart('\uFEFF');
await File.WriteAllTextAsync(
    output,
    "SET lock_timeout = '2s';\nSET statement_timeout = '60s';\n\n" + sql
);

var lint = await RunAsync("squawk", ["--reporter", "gcc", output]);
if (lint == 0)
{
    Console.WriteLine($"Squawk: {output} без зауважень");
}

return lint;

static async Task<int> RunAsync(string program, string[] arguments)
{
    using var process = Process.Start(program, arguments);
    await process.WaitForExitAsync();
    return process.ExitCode;
}
