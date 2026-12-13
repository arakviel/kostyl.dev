// Інтерфейс для читання й обгортка: що вони захищають
using System.Collections.ObjectModel;

List<string> names = ["Олена", "Павло"];

IReadOnlyList<string> view = names;
ReadOnlyCollection<string> wrapper = names.AsReadOnly();

names.Add("Ірина");
Console.WriteLine($"view: {view.Count}, wrapper: {wrapper.Count}");

((List<string>)view).Add("чужий");
Console.WriteLine($"після приведення view: {names.Count}");

Console.WriteLine($"wrapper є List: {(object)wrapper is List<string>}");

try
{
    ((IList<string>)wrapper).Add("чужий");
}
catch (NotSupportedException ex)
{
    Console.WriteLine(ex.Message);
}
