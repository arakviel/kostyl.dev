// Подія UnhandledException: останній запис перед завершенням процесу
AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
{
    Exception error = (Exception)args.ExceptionObject;
    Console.WriteLine($"журнал: {error.Message}, завершення: {args.IsTerminating}");
};

try
{
    Console.WriteLine("робота");
    throw new InvalidOperationException("ніхто не перехопив");
}
finally
{
    Console.WriteLine("finally");
}
