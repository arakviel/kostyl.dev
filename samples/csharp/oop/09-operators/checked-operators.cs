// checked-оператор спрацьовує лише в checked-контексті
Total big = new Total(int.MaxValue);
Total one = new Total(1);

Console.WriteLine((big + one).Value);

try
{
    Total sum = checked(big + one);
    Console.WriteLine(sum.Value);
}
catch (OverflowException)
{
    Console.WriteLine("переповнення");
}

class Total
{
    public int Value { get; }

    public Total(int value) => Value = value;

    public static Total operator +(Total left, Total right) =>
        new Total(unchecked(left.Value + right.Value));

    public static Total operator checked +(Total left, Total right) =>
        new Total(checked(left.Value + right.Value));
}
