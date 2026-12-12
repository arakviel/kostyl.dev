// Звіт про книги власними розширеннями
List<Book> books =
[
    new Book("Місто", 320),
    new Book("Тигролови", 256),
    new Book("Тіні забутих предків", 128)
];

List<string> longTitles = books.Filter(b => b.Pages > 200).Map(b => b.Title);
Console.WriteLine(string.Join(", ", longTitles));

int pages = books.Fold(0, (sum, b) => sum + b.Pages);
Console.WriteLine($"сторінок: {pages}");

string index = books.Map(b => b.Title[0]).Fold("", (text, letter) => text + letter);
Console.WriteLine($"покажчик: {index}");

record Book(string Title, int Pages);

static class Sequences
{
    extension<T>(IEnumerable<T> source)
    {
        public List<T> Filter(Predicate<T> rule)
        {
            List<T> result = [];

            foreach (T item in source)
            {
                if (rule(item))
                {
                    result.Add(item);
                }
            }

            return result;
        }

        public List<TResult> Map<TResult>(Func<T, TResult> transform)
        {
            List<TResult> result = [];

            foreach (T item in source)
            {
                result.Add(transform(item));
            }

            return result;
        }

        public TResult Fold<TResult>(TResult seed, Func<TResult, T, TResult> step)
        {
            TResult result = seed;

            foreach (T item in source)
            {
                result = step(result, item);
            }

            return result;
        }
    }
}
