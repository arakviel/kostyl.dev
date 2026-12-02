// Capacity: як List<T> збільшує внутрішній масив
List<int> list = [];
int last = list.Capacity;
Console.WriteLine($"Count = {list.Count,3}, Capacity = {list.Capacity}");
for (int i = 1; i <= 40; i++)
{
    list.Add(i);
    if (list.Capacity != last)
    {
        last = list.Capacity;
        Console.WriteLine($"Count = {list.Count,3}, Capacity = {list.Capacity}  <- виділено новий масив");
    }
}

List<int> sized = new(capacity: 1000);
Console.WriteLine($"new(capacity: 1000): Count = {sized.Count}, Capacity = {sized.Capacity}");
list.TrimExcess();
Console.WriteLine($"після TrimExcess: Count = {list.Count}, Capacity = {list.Capacity}");
