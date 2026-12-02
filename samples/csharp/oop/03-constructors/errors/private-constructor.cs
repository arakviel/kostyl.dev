// CS0122: закритий конструктор недоступний поза класом
Product product = new Product("Яблука");

class Product
{
    private string _name;

    private Product(string name)
    {
        _name = name;
    }
}
