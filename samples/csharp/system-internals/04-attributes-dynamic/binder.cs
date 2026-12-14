// Помилки, які з dynamic з'являються лише під час виконання
#:property PublishAot=false
using Microsoft.CSharp.RuntimeBinder;

dynamic text = "привіт";
dynamic numbers = new List<int> { 3, 1, 2 };

Try(() => Console.WriteLine(text.Lenght));
Try(() => Console.WriteLine(text.Substring("a")));
Try(() => Console.WriteLine(numbers.First()));
Try(() => Console.WriteLine(Enumerable.First<int>(numbers)));

static void Try(Action action)
{
    try
    {
        action();
    }
    catch (RuntimeBinderException ex)
    {
        Console.WriteLine(ex.Message);
    }
}
