// Рівень 4. DynamicObject, що лічить звертання
#:property PublishAot=false
using System.Dynamic;

dynamic bag = new CountingBag();

bag.Name = "Оля";
bag.Score = 10;
bag.Score = bag.Score + 5;

Console.WriteLine($"{bag.Name}: {bag.Score}");
Console.WriteLine(bag.Report());

class CountingBag : DynamicObject
{
    private readonly Dictionary<string, object?> _values = new();
    private readonly Dictionary<string, int> _reads = new();

    public override bool TrySetMember(SetMemberBinder binder, object? value)
    {
        _values[binder.Name] = value;
        return true;
    }

    public override bool TryGetMember(GetMemberBinder binder, out object? result)
    {
        if (!_values.TryGetValue(binder.Name, out result))
        {
            return false;
        }

        _reads[binder.Name] = _reads.GetValueOrDefault(binder.Name) + 1;
        return true;
    }

    public string Report() =>
        string.Join(", ", _reads.OrderBy(p => p.Key).Select(p => $"{p.Key} читали {p.Value}"));
}
