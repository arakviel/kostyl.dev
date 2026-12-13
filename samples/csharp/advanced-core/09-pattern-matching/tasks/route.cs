// Маршрут за частинами адреси
string[] paths = ["/", "/users", "/users/42", "/users/42/orders", "/docs/api/help", "/x"];

foreach (string path in paths)
{
    string[] parts = path.Split('/', StringSplitOptions.RemoveEmptyEntries);

    string page = parts switch
    {
        [] => "головна",
        ["users"] => "список користувачів",
        ["users", var id] => $"користувач {id}",
        ["users", var id, "orders"] => $"замовлення користувача {id}",
        [.., "help"] => "довідка",
        _ => "404"
    };

    Console.WriteLine($"{path} -> {page}");
}
