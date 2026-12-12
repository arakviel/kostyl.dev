// CS0563 і CS0558: у класі мають бути операнд і модифікатори public static
class Money
{
    public static Money operator +(int left, int right) => new Money();

    static Money operator -(Money left, Money right) => left;
}
