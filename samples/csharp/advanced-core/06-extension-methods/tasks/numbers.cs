// Властивості числа й метод, який приймає дію
Console.WriteLine(1024.IsEven);
Console.WriteLine(1024.Digits);
3.Times(i => Console.Write(i));
Console.WriteLine();

static class IntExtensions
{
    extension(int number)
    {
        public bool IsEven => number % 2 == 0;

        public int Digits => Math.Abs(number).ToString().Length;

        public void Times(Action<int> action)
        {
            for (int i = 0; i < number; i++)
            {
                action(i);
            }
        }
    }
}
