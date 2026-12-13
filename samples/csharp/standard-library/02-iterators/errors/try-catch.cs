// yield return не можна писати всередині try з catch
foreach (int x in Read())
{
}

static IEnumerable<int> Read()
{
    try
    {
        yield return 1;
    }
    catch (FormatException)
    {
    }
}
