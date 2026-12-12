// Що лишається від namespace, using і file після компіляції
using Sb = System.Text.StringBuilder;

Sb builder = new Sb("ok");
Console.WriteLine(builder);
Console.WriteLine(typeof(Shop.Product).FullName);
Console.WriteLine(typeof(Helper).Name);

namespace Shop
{
    class Product
    {
    }
}

file class Helper
{
}
