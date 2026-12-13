// Операції за ключем і що означає «однакові»
List<Point> marks = [new(1, 1), new(1, 1), new(2, 5)];
List<Record> records = [new(1, 1), new(1, 1), new(2, 5)];

Console.WriteLine($"клас:   {marks.Distinct().Count()}");
Console.WriteLine($"record: {records.Distinct().Count()}");
Console.WriteLine($"за ключем: {marks.DistinctBy(p => (p.X, p.Y)).Count()}");

List<Student> students = [new(1, "Олена"), new(2, "Богдан"), new(3, "Ірина")];
int[] expelled = [2];
List<Student> newcomers = [new(3, "Ірина"), new(4, "Марко")];

Console.WriteLine(string.Join(", ", students.ExceptBy(expelled, s => s.Id).Select(s => s.Name)));
Console.WriteLine(string.Join(", ", students.UnionBy(newcomers, s => s.Id).Select(s => s.Name)));
Console.WriteLine(string.Join(", ", students.IntersectBy(expelled, s => s.Id).Select(s => s.Name)));

class Point(int x, int y)
{
    public int X { get; } = x;

    public int Y { get; } = y;
}

record Record(int X, int Y);

record Student(int Id, string Name);
