// DynamicObject: власна реакція на звертання до членів
#:property PublishAot=false
using System.Dynamic;

dynamic row = new Row(new Dictionary<string, string>
{
    ["name"] = "Олена",
    ["city"] = "Львів"
});

Console.WriteLine($"{row.Name}, {row.City}");
Console.WriteLine(row.Has("city"));

try
{
    Console.WriteLine(row.Phone);
}
catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException ex)
{
    Console.WriteLine(ex.Message);
}

class Row(Dictionary<string, string> cells) : DynamicObject
{
    public override bool TryGetMember(GetMemberBinder binder, out object? result)
    {
        bool found = cells.TryGetValue(binder.Name.ToLower(), out string? value);
        result = value;
        return found;
    }

    public bool Has(string column) => cells.ContainsKey(column);
}
