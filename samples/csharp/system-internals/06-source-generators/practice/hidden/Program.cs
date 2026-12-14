// Пароль не потрапляє в ToString
using Generators;

Console.WriteLine(new Account { Login = "marko", Password = "qwerty", Visits = 3 });

[SafeToString]
public partial class Account
{
    public string Login { get; set; } = "";

    [Hidden]
    public string Password { get; set; } = "";

    public int Visits { get; set; }
}
