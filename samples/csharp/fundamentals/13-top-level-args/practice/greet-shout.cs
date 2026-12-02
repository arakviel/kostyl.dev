// Використання: dotnet run greet.cs -- [--name <ім'я>] [--count <n>] [-v | --verbose] [--shout] [--help]
string name = "світ";
int count = 1;
bool verbose = false;
bool shout = false;

for (int i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--help" or "-h":
            Console.WriteLine("використання: greet [--name <ім'я>] [--count <n>] [-v | --verbose] [--shout]");
            return 0;
        case "-v" or "--verbose":
            verbose = true;
            break;
        case "--shout":
            shout = true;
            break;
        case "--name":
            if (++i >= args.Length)
                return Fail("--name потребує значення");
            name = args[i];
            break;
        case "--count":
            if (++i >= args.Length || !int.TryParse(args[i], out count) || count < 1)
                return Fail("--count потребує цілого числа від 1");
            break;
        case var option when option.StartsWith("--name="):
            name = option["--name=".Length..];
            break;
        default:
            return Fail($"невідомий аргумент «{args[i]}»");
    }
}

if (verbose)
    Console.Error.WriteLine($"name = {name}, count = {count}");
string greeting = $"Привіт, {name}!";
if (shout)
    greeting = greeting.ToUpper();
for (int i = 0; i < count; i++)
    Console.WriteLine(greeting);
return 0;

static int Fail(string message)
{
    Console.Error.WriteLine($"greet: {message}");
    return 2;
}
