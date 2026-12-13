// Рівень 2. Посторінковий вивід
string[] books =
[
    "Кобзар", "Маруся", "Захар Беркут", "Тигролови", "Місто",
    "Інтермецо", "Енеїда", "Земля", "Сад Гетсиманський", "Чорна рада", "Лісова пісня"
];

const int Size = 4;
int pages = (books.Length + Size - 1) / Size;

foreach (int page in new[] { 1, 3, 4 })
{
    string[] titles = books.Order().Skip((page - 1) * Size).Take(Size).ToArray();

    Console.WriteLine($"сторінка {page} з {pages}: {(titles.Length == 0 ? "порожньо" : string.Join("; ", titles))}");
}
