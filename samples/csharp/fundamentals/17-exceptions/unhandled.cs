// Необроблений виняток: програма завершується, у stderr друкується стек викликів
Console.WriteLine("початок");
Process("100");
Process("abc");
Console.WriteLine("кінець (не буде надруковано)");

static void Process(string text)
{
    int value = int.Parse(text);
    Console.WriteLine($"прочитано {value}");
}
