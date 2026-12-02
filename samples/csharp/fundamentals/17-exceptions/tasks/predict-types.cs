#pragma warning disable CS8629 // n.Value навмисно читаємо у null
// Розв'язок «Спробуйте: передбачити тип винятку»
string[] titles =
[
    "int.Parse(null)",
    "int? n = null; n.Value",
    "new string('x', -1)",
    "(int)(object)\"s\"",
    "Convert.ToByte(300)",
];

for (int i = 0; i < titles.Length; i++)
{
    try
    {
        Console.WriteLine($"{titles[i],-26} -> {Run(i)}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"{titles[i],-26} -> {ex.GetType().Name}");
    }
}

static int Run(int number)
{
    switch (number)
    {
        case 0:
            return int.Parse(null!);
        case 1:
        {
            int? n = null;
            return n.Value;
        }
        case 2:
            return new string('x', -1).Length;
        case 3:
            return (int)(object)"s";
        default:
            return Convert.ToByte(300);
    }
}
