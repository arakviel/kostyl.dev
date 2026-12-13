// Queue: хто раніше став, той раніше вийшов
Queue<string> printer = new Queue<string>();

printer.Enqueue("звіт.pdf");
printer.Enqueue("фото.png");
printer.Enqueue("квиток.pdf");

Console.WriteLine($"у черзі: {printer.Count}, перший: {printer.Peek()}");
Console.WriteLine($"обхід: {string.Join(", ", printer)}");

while (printer.TryDequeue(out string? document))
{
    Console.WriteLine($"друкую {document}, залишилось {printer.Count}");
}

try
{
    printer.Dequeue();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
}
