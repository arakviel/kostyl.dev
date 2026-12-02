// Способи створити колекцію: від старих до сучасного
// 1. порожня колекція і Add
List<int> a = new List<int>();
a.Add(1);
a.Add(2);
a.Add(3);

// 2. ініціалізатор колекції (C# 3): компілятор сам викликає Add
List<int> b = new List<int> { 1, 2, 3 };

// 3. скорочений new (C# 9): тип береться з оголошення змінної
List<int> c = new() { 1, 2, 3 };

// 4. вираз колекції (C# 12)
List<int> d = [1, 2, 3];

Console.WriteLine($"{string.Join(",", a)} | {string.Join(",", b)} | {string.Join(",", c)} | {string.Join(",", d)}");

// словник і множина: ті самі способи
Dictionary<string, int> m1 = new Dictionary<string, int>();
m1.Add("x", 1);
Dictionary<string, int> m2 = new() { { "x", 1 } };   // пара фігурних дужок на кожну пару
Dictionary<string, int> m3 = new() { ["x"] = 1 };    // індексатор (C# 6)
Console.WriteLine($"{m1["x"]} {m2["x"]} {m3["x"]}");

HashSet<int> s1 = new HashSet<int>();
s1.Add(1);
s1.Add(1);
HashSet<int> s2 = new() { 1, 1 };
HashSet<int> s3 = [1, 1];
Console.WriteLine($"{s1.Count} {s2.Count} {s3.Count}");
