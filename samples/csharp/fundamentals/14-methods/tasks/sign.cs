Console.WriteLine($"Sign(5) = {Sign(5)}, Sign(-3) = {Sign(-3)}, Sign(0) = {Sign(0)}");

int Sign(int x)
{
    if (x > 0)
        return 1;
    if (x < 0)
        return -1;
    return 0;
}
