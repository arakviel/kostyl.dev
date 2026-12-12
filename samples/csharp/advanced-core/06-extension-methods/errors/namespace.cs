// Без using компілятор не знаходить метод
int price = 1250;
Console.WriteLine(price.ToPrice());

namespace Shop.Formatting
{
    static class PriceExtensions
    {
        public static string ToPrice(this int value) => $"{value} грн";
    }
}
