// Перевірка паролів: загальна умова в базовому класі, правило — в похідному
Validator[] validators = [new MinLength(8), new HasDigit(), new NoSpaces()];
string[] passwords = ["qwerty", "correct horse 9", "Tr0mbone-lake", ""];

foreach (string password in passwords)
{
    List<string> failed = [];

    foreach (Validator validator in validators)
    {
        if (!validator.Check(password))
        {
            failed.Add(validator.Rule);
        }
    }

    string result = failed.Count == 0 ? "прийнято" : string.Join(", ", failed);
    Console.WriteLine($"[{password}]: {result}");
}

abstract class Validator
{
    public abstract string Rule { get; }

    public bool Check(string value) => value.Length > 0 && Matches(value);

    protected abstract bool Matches(string value);
}

class MinLength : Validator
{
    private readonly int _length;

    public MinLength(int length) => _length = length;

    public override string Rule => $"щонайменше {_length} символів";

    protected override bool Matches(string value) => value.Length >= _length;
}

class HasDigit : Validator
{
    public override string Rule => "потрібна цифра";

    protected override bool Matches(string value)
    {
        foreach (char symbol in value)
        {
            if (char.IsDigit(symbol))
            {
                return true;
            }
        }

        return false;
    }
}

class NoSpaces : Validator
{
    public override string Rule => "без пробілів";

    protected override bool Matches(string value) => !value.Contains(' ');
}
