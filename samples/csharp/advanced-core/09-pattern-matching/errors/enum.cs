// Усі назви переліку ще не означають усі значення
Status status = Status.New;

Console.WriteLine(status switch
{
    Status.New => "нове",
    Status.Paid => "оплачене"
});

enum Status { New, Paid }
