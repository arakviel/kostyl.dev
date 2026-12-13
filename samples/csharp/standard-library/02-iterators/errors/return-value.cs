// В ітераторі немає звичайного return зі значенням
foreach (int x in Numbers())
{
}

static IEnumerable<int> Numbers()
{
    yield return 1;
    return new List<int>();
}
