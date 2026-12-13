// FailFast завершує процес негайно: finally не виконується
try
{
    Console.WriteLine("try");
    Environment.FailFast("дані пошкоджені, продовжувати не можна");
}
finally
{
    Console.WriteLine("finally");
}
