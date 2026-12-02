// CS7036: щойно в класі є власний конструктор, конструктора без параметрів більше немає
Product product = new Product();

class Product
{
    private string _name;

    public Product(string name)
    {
        _name = name;
    }
}
