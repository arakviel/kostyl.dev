// Розв'язок «Спробуйте: рахунок гри»
Score score = new Score();
Score shared = score;

score += 10;
score += 25;
score++;

Console.WriteLine($"очки: {score.Points}, ходів: {score.Moves}");
Console.WriteLine($"shared: {shared.Points}");

class Score
{
    public int Points { get; private set; }
    public int Moves { get; private set; }

    public void operator +=(int points)
    {
        Points += points;
        Moves++;
    }

    public void operator ++()
    {
        Points++;
        Moves++;
    }
}
