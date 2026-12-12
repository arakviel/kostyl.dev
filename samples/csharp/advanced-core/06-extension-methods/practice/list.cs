// Розширення для списку будь-яких порівнюваних значень
List<int> numbers = [7, 3, 9, 1];
List<string> words = ["груша", "яблуко", "айва"];

Report(numbers);
Report(words);

numbers.SwapItems(0, numbers.Count - 1);
Console.WriteLine(string.Join(" ", numbers));

static void Report<T>(List<T> list) where T : IComparable<T> =>
    Console.WriteLine($"найменше: {list.Smallest}, упорядкований: {list.IsOrdered}");

static class ListTools
{
    extension<T>(List<T> list) where T : IComparable<T>
    {
        public T Smallest
        {
            get
            {
                T best = list[0];

                foreach (T item in list)
                {
                    if (item.CompareTo(best) < 0)
                    {
                        best = item;
                    }
                }

                return best;
            }
        }

        public bool IsOrdered
        {
            get
            {
                for (int i = 1; i < list.Count; i++)
                {
                    if (list[i - 1].CompareTo(list[i]) > 0)
                    {
                        return false;
                    }
                }

                return true;
            }
        }
    }

    extension<T>(List<T> list)
    {
        public void SwapItems(int first, int second) => (list[first], list[second]) = (list[second], list[first]);
    }
}
