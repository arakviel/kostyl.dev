namespace ShopApp.Models;

public class Product
{
    public string Title { get; }
    public decimal Price { get; }

    public Product(string title, decimal price) => (Title, Price) = (title, price);
}
