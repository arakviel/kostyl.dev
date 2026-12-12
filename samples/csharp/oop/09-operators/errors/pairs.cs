// CS0216: оператори порівняння перевантажують тільки парами
class Money
{
    public static bool operator ==(Money left, Money right) => true;

    public static bool operator <(Money left, Money right) => false;
}
