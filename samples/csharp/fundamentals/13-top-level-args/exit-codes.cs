// Код виходу задає return, Environment.Exit або необроблений виняток.
string mode = args.Length > 0 ? args[0] : "ok";
switch (mode)
{
    case "ok":
        Console.WriteLine("успіх");
        return 0;
    case "usage":
        Console.Error.WriteLine("використання: exit-codes.cs [ok|usage|exit|throw|big]");
        return 2;
    case "exit":
        Console.WriteLine("вихід з глибини програми");
        Environment.Exit(5);
        return 0;                  // сюди виконання не дійде
    case "throw":
        throw new InvalidOperationException("помилка в програмі");
    case "big":
        return 300;                // код виходу — один байт на macOS і Linux
    default:
        return 1;
}
