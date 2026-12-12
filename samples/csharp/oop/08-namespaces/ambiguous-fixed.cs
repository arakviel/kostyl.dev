// Конфлікт імен розв'язують псевдонімом або повним ім'ям
using Shop;
using Warehouse;
using StockProduct = Warehouse.Product;

Shop.Product goods = new Shop.Product();
StockProduct stored = new StockProduct();
Console.WriteLine($"{goods.Kind()} і {stored.Kind()}");

namespace Shop
{
    class Product
    {
        public string Kind() => "товар";
    }
}

namespace Warehouse
{
    class Product
    {
        public string Kind() => "позиція складу";
    }
}
