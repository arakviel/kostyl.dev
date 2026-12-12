// Оператор і властивості для «чужого» типу грошей
Money price = new Money(120, 75);
Money delivery = new Money(49, 50);
Money total = price + delivery;

Console.WriteLine(total.Text);
Console.WriteLine(Money.Zero.Text);

record struct Money(int Hryvnias, int Kopiykas);

static class MoneyExtensions
{
    extension(Money money)
    {
        public string Text => $"{money.Hryvnias} грн {money.Kopiykas:00} коп";
    }

    extension(Money)
    {
        public static Money Zero => new Money(0, 0);

        public static Money operator +(Money left, Money right)
        {
            int kopiykas = left.Kopiykas + right.Kopiykas;
            return new Money(left.Hryvnias + right.Hryvnias + kopiykas / 100, kopiykas % 100);
        }
    }
}
