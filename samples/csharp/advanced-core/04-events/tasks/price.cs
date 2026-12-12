// Властивість, яка повідомляє лише про справжню зміну
using System.ComponentModel;

Product product = new Product();
product.PropertyChanged += Printer.Print;

product.Price = 100;
product.Price = 100;
product.Price = 120;

class Product : INotifyPropertyChanged
{
    private decimal _price;

    public event PropertyChangedEventHandler? PropertyChanged;

    public decimal Price
    {
        get => _price;
        set
        {
            if (_price != value)
            {
                _price = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Price)));
            }
        }
    }
}

static class Printer
{
    public static void Print(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is Product product)
        {
            Console.WriteLine($"{e.PropertyName} = {product.Price}");
        }
    }
}
