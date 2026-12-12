// C# 15: union об'єднує типи, які нічого не наслідують
Payment payment = new Card("4149");

string text = payment switch
{
    Cash cash => $"готівка: {cash.Amount} грн",
    Card card => $"картка *{card.Last4}",
};
Console.WriteLine(text);
Console.WriteLine(payment.Value);

record Cash(decimal Amount);

record Card(string Last4);

union Payment(Cash, Card);
