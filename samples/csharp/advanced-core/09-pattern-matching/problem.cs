// Той самий вибір без шаблонів і з шаблонами
object[] items = [42, "звіт", -3, 2.5, ""];

foreach (object item in items)
{
    Console.WriteLine($"{Classic(item),-16}{Modern(item)}");
}

static string Classic(object item)
{
    if (item.GetType() == typeof(int))
    {
        int number = (int)item;

        if (number < 0)
        {
            return "від'ємне число";
        }

        return "число";
    }

    string? text = item as string;

    if (text != null)
    {
        return text.Length == 0 ? "порожній рядок" : "рядок";
    }

    return "інше";
}

static string Modern(object item) => item switch
{
    int and < 0 => "від'ємне число",
    int => "число",
    string { Length: 0 } => "порожній рядок",
    string => "рядок",
    _ => "інше"
};
