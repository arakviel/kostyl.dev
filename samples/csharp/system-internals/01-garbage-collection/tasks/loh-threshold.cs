// Найменша довжина масиву, з якою він потрапляє у LOH
Console.WriteLine($"byte[]: {Threshold(n => new byte[n])}");
Console.WriteLine($"int[]:  {Threshold(n => new int[n])}");

static int Threshold(Func<int, Array> create)
{
    int low = 0;
    int high = 100_000;

    while (low < high)
    {
        int middle = (low + high) / 2;

        if (GC.GetGeneration(create(middle)) == 2)
        {
            high = middle;
        }
        else
        {
            low = middle + 1;
        }
    }

    return low;
}
