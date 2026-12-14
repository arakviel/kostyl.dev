// Аргументи атрибута мають бути сталими
int minimum = 14;

Console.WriteLine(minimum);

class User
{
    [Obsolete(DateTime.Now.ToString())]
    public int Age { get; set; }
}
