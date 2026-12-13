// yield дозволений лише в методі, який повертає послідовність або ітератор
Console.WriteLine(First());

static int First()
{
    yield return 1;
}
