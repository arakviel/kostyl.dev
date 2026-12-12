// Повне ім'я типу: namespace, крапка, ім'я
System.Console.WriteLine("повне ім'я класу Console — System.Console");

System.Text.StringBuilder builder = new System.Text.StringBuilder();
builder.Append("рядок ");
builder.Append("по частинах");
System.Console.WriteLine(builder.ToString());
System.Console.WriteLine(typeof(System.Text.StringBuilder).Namespace);
