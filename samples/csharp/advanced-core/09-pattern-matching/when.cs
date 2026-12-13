// when: умова, яку не записати шаблоном
int limit = 1000;
Payment[] payments = [new(500, "UAH"), new(1500, "UAH"), new(50, "USD"), new(0, "UAH")];

foreach (Payment payment in payments)
{
    string verdict = payment switch
    {
        { Amount: 0 } => "нічого платити",
        { Currency: "UAH", Amount: var amount } when amount > limit => $"понад ліміт на {amount - limit}",
        { Currency: not "UAH" and var currency } => $"конвертація з {currency}",
        _ => "прийнято"
    };

    Console.WriteLine(verdict);
}

record Payment(int Amount, string Currency);
