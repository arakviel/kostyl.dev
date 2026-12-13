// Рівень 4. Спрощення та обчислення виразу
Expr expr = new Add(
    new Mul(new Num(1), new Add(new Num(0), new Num(7))),
    new Neg(new Neg(new Mul(new Num(0), new Num(9)))));

Expr simple = Simplify(expr);

Console.WriteLine(Show(expr));
Console.WriteLine(Show(simple));
Console.WriteLine($"значення: {Evaluate(expr)} і {Evaluate(simple)}");

static Expr Simplify(Expr expr) => expr switch
{
    Add(var left, var right) => (Simplify(left), Simplify(right)) switch
    {
        (Num(0), var other) => other,
        (var other, Num(0)) => other,
        var (l, r) => new Add(l, r)
    },
    Mul(var left, var right) => (Simplify(left), Simplify(right)) switch
    {
        (Num(0), _) or (_, Num(0)) => new Num(0),
        (Num(1), var other) => other,
        (var other, Num(1)) => other,
        var (l, r) => new Mul(l, r)
    },
    Neg(Neg(var inner)) => Simplify(inner),
    Neg(var inner) => new Neg(Simplify(inner)),
    _ => expr
};

static int Evaluate(Expr expr) => expr switch
{
    Num(var value) => value,
    Add(var left, var right) => Evaluate(left) + Evaluate(right),
    Mul(var left, var right) => Evaluate(left) * Evaluate(right),
    Neg(var inner) => -Evaluate(inner),
    _ => throw new ArgumentException("невідомий вузол")
};

static string Show(Expr expr) => expr switch
{
    Num { Value: var value } => value.ToString(),
    Add(var left, var right) => $"({Show(left)} + {Show(right)})",
    Mul(var left, var right) => $"{Show(left)} * {Show(right)}",
    Neg(var inner) => $"-({Show(inner)})",
    _ => "?"
};

abstract record Expr;

record Num(int Value) : Expr;

record Add(Expr Left, Expr Right) : Expr;

record Mul(Expr Left, Expr Right) : Expr;

record Neg(Expr Inner) : Expr;
