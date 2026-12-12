// CS0104: тип Product є в обох підключених namespace
using Shop;
using Warehouse;

Product product = new Product();

namespace Shop
{
    class Product
    {
    }
}

namespace Warehouse
{
    class Product
    {
    }
}
