// .NET 11, C# 15: індексатор в extension-блоці
List<string> days = ["пн", "вт", "ср"];

Console.WriteLine(days[0]);
Console.WriteLine(days["останній"]);

static class ListExtensions
{
    extension(List<string> list)
    {
        public string this[string name] => name == "останній" ? list[list.Count - 1] : list[0];
    }
}
