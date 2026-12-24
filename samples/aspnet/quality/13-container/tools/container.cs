// Перевірка образу застосунку. Запуск із кореня: dotnet run tools/container.cs
// Hadolint і Trivy запускаються з образів Docker, встановлювати їх не треба.
// Сканер не отримує Docker socket: образ передається йому архівом.
using System.Diagnostics;

const string image = "taskmanager:local";
const string archive = "artifacts/image.tar";
const string hadolint = "hadolint/hadolint:v2.17.0";

// версію сканера закріплено за digest: тег у реєстрі можна переставити на інший образ
const string trivy =
    "aquasec/trivy:0.77.0@sha256:6c905f47039ccead7e05e9c452b9a880e02d5a410d7eb6b70fa71fd9f7f54a36";

// репозиторій доступний контейнерам лише для читання
var here = $"{Directory.GetCurrentDirectory()}:/w:ro";
Directory.CreateDirectory("artifacts");
string[] scan = ["run", "--rm", "-v", here, "-w", "/w", "-v", "trivy-cache:/root/.cache/"];

(string Problem, string[] Arguments)[] steps =
[
    (
        "Hadolint має зауваження до Dockerfile",
        ["run", "--rm", "-v", here, "-w", "/w", hadolint, "hadolint", "Dockerfile"]
    ),
    (
        "Небезпечна конфігурація",
        [.. scan, trivy, "config", "--quiet", "--exit-code", "1", "--skip-dirs", "web", "."]
    ),
    ("Build образу не пройшов", ["build", "--quiet", "--tag", image, "."]),
    ("Образ не вдалося зберегти", ["save", "--output", archive, image]),
    (
        "В образі є вразливості, які вже виправлено",
        [
            .. scan,
            trivy,
            "image",
            "--input",
            archive,
            "--quiet",
            "--severity",
            "HIGH,CRITICAL",
            "--ignore-unfixed",
            "--exit-code",
            "1",
            "--table-mode",
            "summary",
        ]
    ),
];

foreach (var (problem, arguments) in steps)
{
    using var process = Process.Start("docker", arguments);
    await process.WaitForExitAsync();

    if (process.ExitCode != 0)
    {
        await Console.Error.WriteLineAsync(problem);
        return process.ExitCode;
    }
}

Console.WriteLine($"Образ {image} пройшов перевірку");
return 0;
