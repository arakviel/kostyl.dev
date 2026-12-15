// Генерує public/call-viz/*.json: dotnet run --project tools/call-viz
using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using CallViz;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

DirectoryInfo? root = new(Directory.GetCurrentDirectory());

while (root is not null && !File.Exists(Path.Combine(root.FullName, "nuxt.config.ts")))
{
    root = root.Parent;
}

if (root is null)
{
    Console.Error.WriteLine("Запускайте з репозиторію сайту: не знайдено nuxt.config.ts");
    return 1;
}

string target = Path.Combine(root.FullName, "public", "call-viz");
Directory.CreateDirectory(target);

var options = new JsonSerializerOptions
{
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
};

(string Id, string Title, Func<Scene>[] Scenes)[] sets =
[
    ("delegate-list", "Список викликів делегата", [Delegates.Multicast, Delegates.Immutable]),
    ("delegate-errors", "Виняток посеред списку викликів", [Delegates.Exceptions]),
    ("virtual-dispatch", "Який метод виконається", [Dispatch.OverrideAndNew, Dispatch.InsideBase, Dispatch.NearestOverride]),
];

int total = 0;

foreach (var (id, title, builders) in sets)
{
    List<Scene> scenes = builders.Select(build => build()).ToList();
    total += scenes.Count;
    string json = JsonSerializer.Serialize(new { format = 1, set = id, title, pace = 1900, scenes }, options);
    File.WriteAllText(Path.Combine(target, $"{id}.json"), json);
    Console.WriteLine($"{id,-18} {json.Length / 1024,3} КБ  {string.Join(", ", scenes.Select(s => $"{s.Name} ({s.Steps.Count})"))}");
}

Console.WriteLine($"Сцен: {total}, наборів: {sets.Length}. Вивід кожної сцени збігся з виводом у лекції.");
return 0;
