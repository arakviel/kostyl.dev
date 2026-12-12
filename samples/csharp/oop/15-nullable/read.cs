// Шість способів дістати число з int?
int? age = 18;
int? unknown = null;

// перевірка HasValue й властивість Value
if (age.HasValue)
{
    Console.WriteLine(age.Value);
}

// порівняння з null
if (unknown != null)
{
    Console.WriteLine(unknown.Value);
}
else
{
    Console.WriteLine("вік невідомий");
}

// шаблон типу: перевірка й нова змінна int одним виразом
if (age is int years)
{
    Console.WriteLine($"років: {years}");
}

// запасне значення оператором ??
Console.WriteLine(unknown ?? -1);

// запасне значення методом
Console.WriteLine(unknown.GetValueOrDefault());
Console.WriteLine(unknown.GetValueOrDefault(16));

// явне приведення
int sure = (int)age;
Console.WriteLine(sure);
