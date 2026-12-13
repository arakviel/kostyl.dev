// yield break закінчує послідовність достроково
string[] input = ["12", "7", "стоп", "99"];

foreach (int value in ReadUntilStop(input))
{
    Console.WriteLine(value);
}

static IEnumerable<int> ReadUntilStop(string[] lines)
{
    foreach (string line in lines)
    {
        if (line == "стоп")
        {
            yield break;
        }

        yield return int.Parse(line);
    }
}
