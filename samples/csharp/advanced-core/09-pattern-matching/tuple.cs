// Кортежний шаблон: таблиця переходів між станами
State state = State.Created;
string[] actions = ["pay", "ship", "cancel", "deliver"];

foreach (string action in actions)
{
    State next = (state, action) switch
    {
        (State.Created, "pay") => State.Paid,
        (State.Paid, "ship") => State.Shipped,
        (State.Shipped, "deliver") => State.Delivered,
        (State.Created or State.Paid, "cancel") => State.Cancelled,
        _ => state
    };

    Console.WriteLine($"{state} + {action} -> {next}");
    state = next;
}

enum State { Created, Paid, Shipped, Delivered, Cancelled }
