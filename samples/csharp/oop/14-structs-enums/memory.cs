// Масив структур — один об'єкт, масив класів — посилання й об'єкт на кожен елемент
long start = GC.GetAllocatedBytesForCurrentThread();
PointValue[] values = new PointValue[1000];
long structs = GC.GetAllocatedBytesForCurrentThread() - start;

start = GC.GetAllocatedBytesForCurrentThread();
PointObject[] objects = new PointObject[1000];
for (int i = 0; i < objects.Length; i++)
{
    objects[i] = new PointObject();
}

long classes = GC.GetAllocatedBytesForCurrentThread() - start;

Console.WriteLine($"{values.Length} структур: {structs} Б");
Console.WriteLine($"{objects.Length} об'єктів: {classes} Б");

struct PointValue
{
    public int X { get; set; }

    public int Y { get; set; }
}

class PointObject
{
    public int X { get; set; }

    public int Y { get; set; }
}
