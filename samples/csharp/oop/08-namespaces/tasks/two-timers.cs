// Розв'язок «Спробуйте: два таймери»
Kitchen.Timer kitchen = new Kitchen.Timer(10);
Sport.Timer sport = new Sport.Timer(3);

Console.WriteLine(kitchen.Describe());
Console.WriteLine(sport.Describe());

namespace Kitchen
{
    class Timer
    {
        private readonly int _minutes;

        public Timer(int minutes) => _minutes = minutes;

        public string Describe() => $"кухня: {_minutes} хв";
    }
}

namespace Sport
{
    class Timer
    {
        private readonly int _rounds;

        public Timer(int rounds) => _rounds = rounds;

        public string Describe() => $"спорт: раундів {_rounds}";
    }
}
