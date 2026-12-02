static int Add(int a, int b)
{
    return checked(a + b);
}

Console.WriteLine(Add(2, 3));
