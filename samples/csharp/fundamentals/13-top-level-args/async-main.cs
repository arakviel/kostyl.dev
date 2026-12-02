// await у top-level коді: компілятор робить <Main>$ асинхронним
Console.WriteLine("початок");
await Task.Delay(100);
Console.WriteLine("після await");
return 7;
