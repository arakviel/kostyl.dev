Book first = new Book("Тигролови", "Багряний");
Book second = new Book("Тигролови", "Багряний");
Book third = new Book("Місто", "Підмогильний");

HashSet<Book> shelf = [first, second, third];

Console.WriteLine(first == second);
Console.WriteLine(shelf.Count);
Console.WriteLine(third);

record Book(string Title, string Author);
