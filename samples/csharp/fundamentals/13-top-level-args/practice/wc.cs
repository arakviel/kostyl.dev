if (!Console.IsInputRedirected)
{
    Console.Error.WriteLine("wc: дані очікуються зі stdin: echo текст | dotnet run wc.cs  або  dotnet run wc.cs < файл");
    return 2;
}

string text = Console.In.ReadToEnd();
int lines = text.Split('\n').Length - (text.EndsWith('\n') ? 1 : 0);
int words = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
Console.WriteLine($"рядків {lines}, слів {words}, символів {text.Length}");
return 0;
