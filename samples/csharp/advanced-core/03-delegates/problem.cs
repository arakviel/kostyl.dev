// Два методи відрізняються лише умовою всередині циклу
int[] numbers = [4, -2, 7, 0, 10];

Console.WriteLine(CountEven(numbers));
Console.WriteLine(CountPositive(numbers));

static int CountEven(int[] numbers)
{
    int count = 0;

    foreach (int number in numbers)
    {
        if (number % 2 == 0)
        {
            count++;
        }
    }

    return count;
}

static int CountPositive(int[] numbers)
{
    int count = 0;

    foreach (int number in numbers)
    {
        if (number > 0)
        {
            count++;
        }
    }

    return count;
}
