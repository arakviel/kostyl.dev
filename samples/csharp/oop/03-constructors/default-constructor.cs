#pragma warning disable CS0649 // поля навмисно не ініціалізуємо
// Конструктор за замовчуванням: клас без власних конструкторів, new Product() виконує порожній конструктор
Product product = new Product();
Console.WriteLine(product.Describe());

class Product
{
    private string _name = "";
    private decimal _price;
    private int _quantity;

    public string Describe()
    {
        return $"«{_name}»: ціна {_price}, кількість {_quantity}";
    }
}
