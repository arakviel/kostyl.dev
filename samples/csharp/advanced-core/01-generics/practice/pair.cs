Pair<string, int> score = new Pair<string, int>("Олена", 91);
Pair<int, string> reversed = score.Swap();

Console.WriteLine(score);
Console.WriteLine(reversed);
Console.WriteLine(reversed.Swap() == score);

record Pair<TFirst, TSecond>(TFirst First, TSecond Second)
{
    public Pair<TSecond, TFirst> Swap() => new Pair<TSecond, TFirst>(Second, First);
}
