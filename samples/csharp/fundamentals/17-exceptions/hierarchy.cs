// Ланцюжок базових типів стандартних винятків: від конкретного до Exception
Type[] types =
[
    typeof(DivideByZeroException),
    typeof(OverflowException),
    typeof(ArgumentNullException),
    typeof(ArgumentOutOfRangeException),
    typeof(FormatException),
    typeof(InvalidCastException),
    typeof(NullReferenceException),
    typeof(IndexOutOfRangeException),
    typeof(InvalidOperationException),
    typeof(KeyNotFoundException),
    typeof(FileNotFoundException),
    typeof(NotSupportedException),
    typeof(NotImplementedException),
];

foreach (Type type in types)
{
    string chain = type.Name;
    for (Type? t = type.BaseType; t is not null; t = t.BaseType)
    {
        chain += " -> " + t.Name;
    }
    Console.WriteLine(chain);
}
