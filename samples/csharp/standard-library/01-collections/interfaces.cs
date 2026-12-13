// Параметр-інтерфейс приймає будь-яку колекцію, яка його реалізує
List<int> list = [1, 2, 3];
int[] array = [4, 5];
Queue<int> queue = new Queue<int>([6, 7, 8]);
HashSet<int> set = [9];

Console.WriteLine($"перебір: {Sum(list)} {Sum(array)} {Sum(queue)} {Sum(set)}");
Console.WriteLine($"кількість: {Size(list)} {Size(array)} {Size(queue)} {Size(set)}");
Console.WriteLine($"за індексом: {LastItem(list)} {LastItem(array)}");

AddZero(list);
AddZero(set);
Console.WriteLine($"після Add: {list.Count} {set.Count}");

static int Sum(IEnumerable<int> items)
{
    int total = 0;

    foreach (int item in items)
    {
        total += item;
    }

    return total;
}

static int Size(IReadOnlyCollection<int> items) => items.Count;

static int LastItem(IReadOnlyList<int> items) => items[items.Count - 1];

static void AddZero(ICollection<int> items) => items.Add(0);
