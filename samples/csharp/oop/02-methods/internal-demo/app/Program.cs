using Bank.Core;

Account account = new Account();
account.owner = "Олена";
account.Deposit(250);
Console.WriteLine($"баланс: {account.GetBalance()}");
