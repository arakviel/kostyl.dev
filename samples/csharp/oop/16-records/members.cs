// Один рядок, у якому компілятор створює більше десятка членів
Person person = new Person("Олена");
Console.WriteLine(person);

record Person(string Name);
