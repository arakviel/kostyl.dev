// Рівень 4. Таблиця результатів, яка завжди впорядкована
Leaderboard board = new();

board.Set("Оля", 120);
board.Set("Макс", 150);
board.Set("Ніна", 150);
board.Set("Тарас", 90);
board.Top(3);
board.Set("Тарас", 200);
board.Set("Макс", 100);
board.Top(3);

class Leaderboard
{
    private readonly Dictionary<string, int> _scores = new();
    private readonly SortedSet<Result> _ranking = new(new ResultComparer());

    public void Set(string name, int score)
    {
        if (_scores.TryGetValue(name, out int old))
        {
            _ranking.Remove(new Result(name, old));
        }

        _scores[name] = score;
        _ranking.Add(new Result(name, score));
    }

    public void Top(int count)
    {
        int place = 0;

        foreach (Result result in _ranking)
        {
            Console.WriteLine($"{++place}. {result.Name} {result.Score}");

            if (place == count)
            {
                break;
            }
        }

        Console.WriteLine();
    }
}

record Result(string Name, int Score);

class ResultComparer : IComparer<Result>
{
    public int Compare(Result? left, Result? right)
    {
        int byScore = (right?.Score ?? 0).CompareTo(left?.Score ?? 0);
        return byScore != 0 ? byScore : string.CompareOrdinal(left?.Name, right?.Name);
    }
}
