namespace ShopApp.Services;

public class Cart
{
    private readonly List<Product> _items = [];

    public int Count => _items.Count;
    public decimal Total { get; private set; }

    public void Add(Product product)
    {
        _items.Add(product);
        Total += product.Price;
    }
}
