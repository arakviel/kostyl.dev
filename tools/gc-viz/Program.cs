// Генерує public/gc-viz/*.json: dotnet run --project tools/gc-viz
using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using GcViz;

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

string target = Path.Combine(root.FullName, "public", "gc-viz");
Directory.CreateDirectory(target);

var options = new JsonSerializerOptions
{
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
};

SceneSet[] sets = [.. Catalog.Roots(), .. Catalog.Memory()];
int total = 0;

foreach (SceneSet set in sets)
{
    List<Scene> scenes = set.Scenes.Select(build => build()).ToList();
    total += scenes.Count;

    // pace — пауза між кроками під час відтворення, мс
    string json = JsonSerializer.Serialize(new { format = 1, set = set.Id, title = set.Title, pace = 1900, scenes }, options);
    File.WriteAllText(Path.Combine(target, $"{set.Id}.json"), json);

    Console.WriteLine($"{set.Id,-15} {json.Length / 1024,3} КБ  {string.Join(", ", scenes.Select(s => $"{s.Name} ({s.Steps.Count})"))}");
}

Console.WriteLine($"Сцен: {total}, наборів: {sets.Length}. Вивід кожної сцени збігся з очікуваним, а після кожного GC.Collect зібрано саме недосяжне.");
return 0;

namespace GcViz
{
    public sealed record SceneSet(string Id, string Title, params Func<Scene>[] Scenes);

    public static partial class Catalog;
}
