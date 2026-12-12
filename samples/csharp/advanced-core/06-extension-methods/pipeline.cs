// Ланцюжок власних операцій над усім, що можна обійти foreach
List<int> numbers = [4, -2, 7, 0, 10];

List<int> squares = numbers.Filter(n => n > 0).Map(n => n * n);
Console.WriteLine(string.Join(" ", squares));
Console.WriteLine(squares.Total(n => n));

int[] array = [1, 2, 3];
Console.WriteLine(array.Filter(n => n % 2 == 1).Total(n => n));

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

        public int Total(Func<T, int> value)
        {
            int total = 0;

            foreach (T item in source)
            {
                total += value(item);
            }

            return total;
        }
    }
}
