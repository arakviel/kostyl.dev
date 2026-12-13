// Рівень 2. Розбір налаштувань key=value
ReadOnlySpan<char> config = "host=localhost; port=8080;debug=true;broken; retries = 3";

int port = 0;
int retries = 0;

foreach (Range range in config.Split(';'))
{
    ReadOnlySpan<char> pair = config[range].Trim();
    int equals = pair.IndexOf('=');

    if (equals < 0)
    {
        Console.WriteLine($"пропущено: {pair}");
        continue;
    }

    ReadOnlySpan<char> key = pair[..equals].TrimEnd();
    ReadOnlySpan<char> value = pair[(equals + 1)..].TrimStart();

    Console.WriteLine($"{key} -> {value}");

    if (key.SequenceEqual("port"))
    {
        port = int.Parse(value);
    }
    else if (key.SequenceEqual("retries"))
    {
        retries = int.Parse(value);
    }
}

Console.WriteLine($"port + retries = {port + retries}");
