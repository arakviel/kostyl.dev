// Усі тести рішення з покриттям. Запуск із кореня: dotnet run tools/test.cs
// Код виходу не 0, якщо тест упав або покриття нижче порогу.
using System.Diagnostics;

const string results = "TestResults";

// старі звіти інакше потраплять у підсумок разом із новими
if (Directory.Exists(results))
{
    Directory.Delete(results, recursive: true);
}

var exitCode = await RunAsync(
    "test",
    "--solution",
    "TaskManager.slnx",
    "--results-directory",
    results,
    "--coverage",
    "--coverage-output-format",
    "cobertura",
    "--coverage-settings",
    Path.GetFullPath("coverage.config")
);

if (exitCode != 0)
{
    return exitCode;
}

var reportCode = await RunAsync(
    "reportgenerator",
    $"-reports:{results}/*.cobertura.xml",
    $"-targetdir:{results}/report",
    "-reporttypes:Html;TextSummary",
    "-verbosity:Warning",
    "minimumCoverageThresholds:lineCoverage=80",
    "minimumCoverageThresholds:branchCoverage=80"
);

// підсумок у консоль, щоб не відкривати звіт заради двох чисел
foreach (var line in await File.ReadAllLinesAsync($"{results}/report/Summary.txt"))
{
    if (line.Contains("Line coverage:") || line.Contains("Branch coverage:"))
    {
        Console.WriteLine(line.Trim());
    }
}

return reportCode;

static async Task<int> RunAsync(params string[] arguments)
{
    using var process = Process.Start("dotnet", arguments);
    await process.WaitForExitAsync();
    return process.ExitCode;
}
