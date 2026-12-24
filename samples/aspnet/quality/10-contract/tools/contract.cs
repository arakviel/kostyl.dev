// Перевірка контракту API. Запуск із кореня:
//   dotnet run tools/contract.cs -- <гілка або коміт для порівняння>
using System.Diagnostics;

const string contract = "openapi.json";
const string types = "web/src/api/schema.d.ts";
var npm = OperatingSystem.IsWindows() ? "npm.cmd" : "npm";

var baseline = args.Length == 1 ? args[0] : "main";

(string Problem, string Program, string[] Arguments)[] steps =
[
    // build переписує openapi.json за кодом
    (
        "Build не пройшов",
        "dotnet",
        ["build", "src/TaskManager.Api", "--verbosity", "quiet", "--tl:off"]
    ),
    (
        $"{contract} застарів: зробіть його коміт",
        "git",
        ["diff", "--exit-code", "--stat", contract]
    ),
    (
        "Зміни ламають клієнтів",
        "oasdiff",
        ["breaking", $"{baseline}:{contract}", contract, "--fail-on", "ERR"]
    ),
    (
        "Типи фронтенду застаріли: npm run api",
        npm,
        ["--prefix", "web", "run", "api", "--", "--check"]
    ),
    ("Фронтенд не компілюється з новими типами", npm, ["--prefix", "web", "run", "typecheck"]),
];

foreach (var (problem, program, arguments) in steps)
{
    using var process = Process.Start(program, arguments);
    await process.WaitForExitAsync();

    if (process.ExitCode != 0)
    {
        await Console.Error.WriteLineAsync(problem);
        return process.ExitCode;
    }
}

Console.WriteLine($"Контракт: {contract} і {types} актуальні, ламких змін щодо {baseline} немає");
return 0;
