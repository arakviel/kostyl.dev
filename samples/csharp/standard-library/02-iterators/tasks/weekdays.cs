// Колекція днів тижня з власним порядком
using System.Collections;

Week week = new(startFromSunday: false);
Console.WriteLine(string.Join(" ", week));

Week american = new(startFromSunday: true);
Console.WriteLine(string.Join(" ", american));

class Week : IEnumerable<string>
{
    private static readonly string[] Days = ["пн", "вт", "ср", "чт", "пт", "сб", "нд"];
    private readonly bool _startFromSunday;

    public Week(bool startFromSunday) => _startFromSunday = startFromSunday;

    public IEnumerator<string> GetEnumerator()
    {
        int start = _startFromSunday ? 6 : 0;

        for (int i = 0; i < Days.Length; i++)
        {
            yield return Days[(start + i) % Days.Length];
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
