// CS0019: оголошено лише Money * int, а записано int * Money
Money ticket = new Money();
Money family = 4 * ticket;

class Money
{
    public static Money operator *(Money money, int count) => money;
}
