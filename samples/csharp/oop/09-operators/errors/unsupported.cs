// CS1020: присвоєння = та логічне && не перевантажують
class Money
{
    public static Money operator =(Money left, Money right) => left;

    public static Money operator &&(Money left, Money right) => left;
}
