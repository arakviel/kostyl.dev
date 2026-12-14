// Знайти в збірці всі реалізації інтерфейсу й викликати їх
#:property PublishAot=false
using System.Reflection;

Assembly assembly = Assembly.GetExecutingAssembly();

var commands = assembly.GetTypes()
    .Where(t => t.IsAssignableTo(typeof(ICommand)) && t is { IsClass: true, IsAbstract: false })
    .OrderBy(t => t.Name)
    .Select(t => (ICommand)Activator.CreateInstance(t)!);

foreach (ICommand command in commands)
{
    Console.WriteLine($"{command.GetType().Name}: {command.Run()}");
}

interface ICommand
{
    string Run();
}

class Hello : ICommand
{
    public string Run() => "вітання";
}

class Time : ICommand
{
    public string Run() => "котра година";
}

abstract class Base : ICommand
{
    public abstract string Run();
}
