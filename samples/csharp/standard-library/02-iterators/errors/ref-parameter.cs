// Ітератор не може мати параметрів ref, in, out
int start = 1;

foreach (int x in Count(ref start))
{
}

static IEnumerable<int> Count(ref int value)
{
    yield return value;
}
