// Усі способи оголосити змінну типу int?
int? number = 5;
int? missing = null;
int? byDefault = default;
Nullable<int> full = 7;
int? constructed = new int?(3);
int? empty = new int?();
int? zero = new();

Print("number", number);
Print("missing", missing);
Print("byDefault", byDefault);
Print("full", full);
Print("constructed", constructed);
Print("empty", empty);
Print("zero", zero);

void Print(string name, int? value)
{
    string text = value?.ToString() ?? "null";
    Console.WriteLine($"{name,-12} HasValue: {value.HasValue,-6} значення: {text}");
}
