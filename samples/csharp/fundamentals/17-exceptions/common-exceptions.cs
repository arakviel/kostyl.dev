#pragma warning disable CS8629 // n.Value навмисно читаємо у null
// Типові винятки і те, що їх викликає
string[] titles =
[
    "ділення цілих на нуль",
    "індекс за межами масиву",
    "null.Length",
    "int.Parse(\"12x\")",
    "int.Parse(\"3000000000\")",
    "checked(int.MaxValue + 1)",
    "(string)(object)5",
    "int? без значення: .Value",
    "string.Join(\",\", null)",
    "\"abc\".Substring(5)",
    "Convert.ToInt32(\"\")",
    "new int[n] при n = -1",
];

for (int i = 0; i < titles.Length; i++)
{
    try
    {
        Console.WriteLine($"{titles[i],-32} -> {Run(i)}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"{titles[i],-32} -> {ex.GetType().Name}");
        Console.WriteLine($"{"",-32}    {ex.Message.ReplaceLineEndings(" ")}");
    }
}

// Виконує помилку з номером number
static int Run(int number)
{
    switch (number)
    {
        case 0:
        {
            int z = 0;
            return 5 / z;
        }
        case 1:
        {
            int[] a = new int[3];
            return a[3];
        }
        case 2:
        {
            string? s = null;
            return s!.Length;
        }
        case 3:
            return int.Parse("12x");
        case 4:
            return int.Parse("3000000000");
        case 5:
        {
            int m = int.MaxValue;
            return checked(m + 1);
        }
        case 6:
            return ((string)(object)5).Length;
        case 7:
        {
            int? n = null;
            return n.Value;
        }
        case 8:
        {
            string[]? list = null;
            return string.Join(",", list!).Length;
        }
        case 9:
            return "abc".Substring(5).Length;
        case 10:
            return Convert.ToInt32("");
        default:
        {
            int n = -1;
            return new int[n].Length;
        }
    }
}
