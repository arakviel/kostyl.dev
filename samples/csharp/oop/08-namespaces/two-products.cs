// Два класи Product у різних namespace не конфліктують
Shop.Product book = new Shop.Product("Кобзар", 350m);
Warehouse.Product box = new Warehouse.Product("A-17", 24);

Console.WriteLine(book.Describe());
Console.WriteLine(box.Describe());

namespace Shop
{
    class Product
    {
        private readonly string _title;
        private readonly decimal _price;

        public Product(string title, decimal price) => (_title, _price) = (title, price);

        public string Describe() => $"товар: {_title}, {_price:F2} грн";
    }
}

namespace Warehouse
{
    class Product
    {
        private readonly string _cell;
        private readonly int _count;

        public Product(string cell, int count) => (_cell, _count) = (cell, count);

        public string Describe() => $"комірка {_cell}: {_count} шт.";
    }
}
