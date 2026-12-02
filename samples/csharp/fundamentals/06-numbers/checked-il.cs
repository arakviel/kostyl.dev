// IL: звичайне додавання — add, у checked — add.ovf; приведення — conv.i4 і conv.ovf.i4.
Console.WriteLine(Add(1, 2));
Console.WriteLine(AddChecked(1, 2));
Console.WriteLine(ToInt(5L));
Console.WriteLine(ToIntChecked(5L));

static int Add(int a, int b)
{
    return a + b;
}
static int AddChecked(int a, int b)
{
    return checked(a + b);
}
static int ToInt(long value)
{
    return (int)value;
}
static int ToIntChecked(long value)
{
    return checked((int)value);
}
