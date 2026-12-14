// Назви значень enum без рефлексії
using Generators;

foreach (Status status in new[] { Status.New, Status.Paid, (Status)7 })
{
    Console.WriteLine(status.ToText());
}

[EnumText]
enum Status
{
    New,
    Paid,
    Sent
}
