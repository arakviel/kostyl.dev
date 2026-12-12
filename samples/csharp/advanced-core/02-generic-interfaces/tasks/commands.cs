// Кожна команда знає своє слово і вміє створити себе з аргументу
Execute<Echo>("привіт");
Execute<Stars>("3");

static void Execute<T>(string argument) where T : ICommand<T>
{
    Console.Write($"{T.Keyword} {argument} -> ");
    T.Create(argument).Run();
}

interface ICommand<TSelf> where TSelf : ICommand<TSelf>
{
    static abstract string Keyword { get; }

    static abstract TSelf Create(string argument);

    void Run();
}

class Echo : ICommand<Echo>
{
    private readonly string _text;

    public Echo(string text) => _text = text;

    public static string Keyword => "echo";

    public static Echo Create(string argument) => new Echo(argument);

    public void Run() => Console.WriteLine(_text);
}

class Stars : ICommand<Stars>
{
    private readonly int _count;

    public Stars(int count) => _count = count;

    public static string Keyword => "stars";

    public static Stars Create(string argument) => new Stars(int.Parse(argument));

    public void Run() => Console.WriteLine(new string('*', _count));
}
