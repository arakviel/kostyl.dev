// Базовий запис і варіанти зі своїми даними
Payment[] payments = [new Cash(120), new Card(85, "4149")];

foreach (Payment payment in payments)
{
    Console.WriteLine(Describe(payment));
}

string Describe(Payment payment) => payment switch
{
    Cash cash => $"готівка: {cash.Amount} грн",
    Card card => $"картка *{card.Last4}: {card.Amount} грн",
    _ => "невідомий спосіб оплати"
};

abstract record Payment(decimal Amount);

record Cash(decimal Amount) : Payment(Amount);

record Card(decimal Amount, string Last4) : Payment(Amount);
