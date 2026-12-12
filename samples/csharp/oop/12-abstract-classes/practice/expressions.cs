// Арифметичний вираз як дерево об'єктів: кожен вузол сам себе обчислює
Expression price = new Sum(new Number(100), new Product(new Number(3), new Number(25)));
Expression discounted = new Product(price, new Number(0.9));
Expression debt = new Negation(new Sum(new Number(2), new Number(5)));

Expression[] expressions = [price, discounted, debt];

foreach (Expression expression in expressions)
{
    Console.WriteLine($"{expression} = {expression.Evaluate()}");
}

abstract class Expression
{
    public abstract double Evaluate();

    public abstract override string ToString();
}

class Number : Expression
{
    private readonly double _value;

    public Number(double value) => _value = value;

    public override double Evaluate() => _value;

    public override string ToString() => $"{_value}";
}

abstract class Binary : Expression
{
    protected Expression Left { get; }

    protected Expression Right { get; }

    protected Binary(Expression left, Expression right)
    {
        Left = left;
        Right = right;
    }

    protected abstract char Sign { get; }

    public override string ToString() => $"({Left} {Sign} {Right})";
}

class Sum : Binary
{
    public Sum(Expression left, Expression right) : base(left, right) { }

    protected override char Sign => '+';

    public override double Evaluate() => Left.Evaluate() + Right.Evaluate();
}

class Product : Binary
{
    public Product(Expression left, Expression right) : base(left, right) { }

    protected override char Sign => '*';

    public override double Evaluate() => Left.Evaluate() * Right.Evaluate();
}

class Negation : Expression
{
    private readonly Expression _inner;

    public Negation(Expression inner) => _inner = inner;

    public override double Evaluate() => -_inner.Evaluate();

    public override string ToString() => $"-{_inner}";
}
